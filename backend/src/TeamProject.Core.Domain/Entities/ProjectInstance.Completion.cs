using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.Results;
using TeamProject.Domain.Events;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.Subgroup;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.Core.Domain.Entities
{
    public partial class ProjectInstance
    {
        /// <summary>
        /// Признак завершения всех работ в экземпляре проекта. Для завершенных проектов оценки студентов публикуются в БРС.
        /// </summary>
        public bool Completed { get; private set; }

        /// <summary>
        /// Дата и время завершения проекта
        /// </summary>
        public DateTime? CompletedAt { get; private set; }

        /// <summary>
        /// Данные о студентах проекта заблокированы от изменений.
        /// Это происходит при первом завершении проекта.
        /// Переоткрытие проекта не сбрасывает данных признак.
        /// Новые данные из ИТС о студентах игнорируются.
        /// </summary>
        public bool StudentsLocked { get; private set; }

        /// <summary>
        /// Сводная оценка экспертной комиссии (СОЭК)
        /// </summary>
        public short? ExpertsScore { get; private set; }

        /// <summary>
        /// Закрыт по неявке команды на защиту
        /// </summary>
        public bool ClosedWithoutDefence { get; set; }

        /// <summary>
        /// Подтвержденный уровень сложности
        /// </summary>
        public ProjectLevel? DifficultyLevel { get; set; }

        private ProjectInstanceProtocolEntity? protocol;

        /// <summary>
        /// Протокол защиты проекта
        /// </summary>
        public ProjectInstanceProtocolEntity? Protocol => protocol;

        /// <summary>
        /// Бросить исключение, если проект завершен
        /// </summary>
        [Obsolete("Переделать с использованием Result<T>")]
        private void ThrowExceptionIfProjectCompleted()
        {
            if (Completed)
            {
                throw new InvalidOperationException(ERROR_PROJECT_IS_COMPLETED);
            }
        }

        public bool HasExpertsScore()
        {
            if (EduPeriod.IsLegacyCalculation())
            {
                return GetSubgroupsWithStudents().All(x => x.ExpertsScore.HasValue);
            }
            else
            {
                return ExpertsScore.HasValue;
            }
        }

        public short? GetExpertScoreForTheSubgroup(SubgroupId subgroupId)
        {
            if (EduPeriod.IsLegacyCalculation())
            {
                return Kind == ProjectKind.CORE
                    ? subgroups.Max(x => x.ExpertsScore)
                    : subgroups.SingleOrDefault(x => x.Id == subgroupId)?.ExpertsScore;
            }
            else
            {
                throw new InvalidOperationException("Use the project instance expert score");
            }
        }

        private void SetExpertsScore(short? expertsScore)
        {
            ExpertsScore = expertsScore;

            if (EduPeriod.IsLegacyCalculation())
            {
                foreach (var subgroup in subgroups)
                {
                    subgroup.SetExpertsScore(expertsScore);
                }
            }
        }

        private void SetProtocol(IAuthenticatedUser user, UploadedFile file)
        {
            if (protocol is null)
            {
                protocol = new ProjectInstanceProtocolEntity(Id, user.Guid, file);
            }
            else
            {
                protocol.ChangeFile(user.Guid, file);
            }
        }

        public ActionAvailabilityResult CanBeCompleted()
        {
            if (Completed)
            {
                return ActionAvailabilityResult.Unavailable(ERROR_PROJECT_IS_COMPLETED);
            }

            if (!IsIterationsCompleted())
            {
                return ActionAvailabilityResult.Unavailable("Есть незавершенные итерации");
            }

            return ActionAvailabilityResult.Available();
        }

        /// <summary>
        /// Завершить проект без проведения защиты
        /// </summary>
        public Result CompleteWithoutDefence(IAuthenticatedUser user, UploadedFile? newProtocol)
        {
            List<string> errors = [];

            if (!HasPermissionToCompleteProject(user))
            {
                return Result.Failure("Вам не разрешено это действие");
            }

            var availability = CanBeCompleted();

            if (!availability)
            {
                errors.AddRange(availability.Reasons);
            }

            if (newProtocol is not null)
            {
                SetProtocol(user, newProtocol);
            }

            if (protocol is null)
            {
                errors.Add("Отсутствует протокол экспертной комиссии");
            }

            if (0 < errors.Count)
            {
                return Result.Failure(errors);
            }
            else
            {
                Completed = true;
                CompletedAt = DateTime.UtcNow;
                StudentsLocked = true;
                ClosedWithoutDefence = true;
                DifficultyLevel = ProjectLevel.A;
                SetExpertsScore(0);

                AddDomainEvent(new ProjectInstanceCompleted(user.Guid, Id, ProjectId, Number, DifficultyLevel, ExpertsScore));

                return Result.Success();
            }
        }

        /// <summary>
        /// Завершить проект
        /// </summary>
        public Result Complete(IAuthenticatedUser user, ProjectLevel difficultyLevel, short expertsScore, UploadedFile? newProtocol = null)
        {
            List<string> errors = [];

            if (!HasPermissionToCompleteProject(user))
            {
                return Result.Failure("Вам не разрешено это действие");
            }

            var availability = CanBeCompleted();

            if (!availability)
            {
                errors.AddRange(availability.Reasons);
            }

            if (expertsScore < 0 || 100 < expertsScore)
            {
                errors.Add("Оценка СОЭК должна быть в диапазоне от 0 до 100 включительно");
            }

            if (!HasProjectPresentation())
            {
                errors.Add("Отсутствует презентация проекта");
            }

            if (!HasProjectReport())
            {
                errors.Add("Отсутствует отчет по проекту");
            }

            if (newProtocol is not null)
            {
                SetProtocol(user, newProtocol);
            }

            if (protocol is null)
            {
                errors.Add("Отсутствует протокол экспертной комиссии");
            }

            if (0 < errors.Count)
            {
                return Result.Failure(errors);
            }
            else
            {
                Completed = true;
                CompletedAt = DateTime.UtcNow;
                StudentsLocked = true;
                ClosedWithoutDefence = false;
                DifficultyLevel = difficultyLevel;
                SetExpertsScore(expertsScore);

                AddDomainEvent(new ProjectInstanceCompleted(user.Guid, Id, ProjectId, Number, DifficultyLevel, ExpertsScore));

                return Result.Success();
            }
        }

        /// <summary>
        /// Отменить закрытие ведомости
        /// </summary>
        public void ReOpenExamSheet(UserGuid initiator)
        {
            if (!Completed)
            {
                throw new InvalidOperationException(ERROR_PROJECT_IS_NOT_COMPLETED);
            }

            Completed = false;
            CompletedAt = null;

            AddDomainEvent(new ProjectInstanceUncompleted(initiator, Id, ProjectId, Number));
        }

        /// <summary>
        /// Отменить блокировку состава команды (при получении сведений из ИТС состав студентов будет обновляться)
        /// </summary>
        public void UnlockStudentTeam()
        {
            StudentsLocked = false;
        }
    }
}
