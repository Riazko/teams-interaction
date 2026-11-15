using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.Results;
using TeamProject.Domain.Events;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.Core.Domain.Entities
{
    public partial class ProjectInstance
    {
        private readonly List<Iteration> iterations = [];

        /// <summary>
        /// Получить итерации экземпляра проекта
        /// </summary>
        public IReadOnlyCollection<Iteration> Iterations => iterations.OrderBy(x => x.Beginning).ToArray().AsReadOnly();

        /// <summary>
        /// Создать итерацию
        /// </summary>
        public Iteration AddIteration(UserGuid creatorId, string title, string? description, DateRange livePeriod)
        {
            ThrowExceptionIfProjectCompleted();

            if (!IsItPossibleToCreateTheIterationAsync(livePeriod))
            {
                throw new InvalidOperationException("Период выполнения создаваемой итерации пересекается с периодом выполнения другой итерации");
            }

            var livePeriods = iterations.Select(iteration => iteration.LivePeriod).Union([livePeriod]);
            var gradingPeriods = GetGradingPeriods(livePeriods);

            foreach (var iteration in iterations)
            {
                iteration.SetGradingPeriod(gradingPeriods[iteration.LivePeriod]);
            }

            var newIteration = new Iteration(creatorId, Id, title, description, livePeriod, gradingPeriods[livePeriod]);

            iterations.Add(newIteration);

            return newIteration;
        }

        /// <summary>
        /// Изменить итерацию
        /// </summary>
        public void ChangeIteration(UserGuid initiatorId, IterationId iterationId, string title, string? description, DateRange livePeriod)
        {
            ThrowExceptionIfProjectCompleted();

            var iteration = iterations.SingleOrDefault(x => x.Id == iterationId);

            if (iteration is not null)
            {
                if (!IsItPossibleToUpdateTheIterationDatesAsync(iterationId, livePeriod))
                {
                    throw new InvalidOperationException("Период выполнения этой итерации пересекается с периодом выполнения другой итерации");
                }

                iteration.Title = title;
                iteration.Description = description;
                iteration.SetDates(livePeriod);

                RecalculateGradingPeriods();

                AddDomainEvent(new IterationChanged(initiatorId, iteration.Id, Id, iteration.Title, iteration.LivePeriod));
            }
        }

        /// <summary>
        /// Удалить итерацию
        /// </summary>
        public void RemoveIteration(UserGuid initiatorId, IterationId iterationId)
        {
            ThrowExceptionIfProjectCompleted();

            var iteration = iterations.SingleOrDefault(x => x.Id == iterationId);

            if (iteration is not null)
            {
                iterations.Remove(iteration);

                RecalculateGradingPeriods();

                AddDomainEvent(new IterationDeleted(initiatorId, iteration.Id, iteration.InstanceId, iteration.Title, iteration.LivePeriod));
            }
        }

        /// <summary>
        /// Пересчитать периоды для оценивания итераций после редактирования либо удаления итерации
        /// </summary>
        public void RecalculateGradingPeriods()
        {
            var gradingPeriods = GetGradingPeriods(iterations.Select(iteration => iteration.LivePeriod));

            foreach (var iteration in iterations)
            {
                iteration.SetGradingPeriod(gradingPeriods[iteration.LivePeriod]);
            }
        }

        /// <summary>
        /// Рассчитать периоды для оценивания итераций
        /// </summary>
        /// <param name="livePeriods">Периоды проведения итераций</param>
        private static Dictionary<DateRange, DateRange> GetGradingPeriods(IEnumerable<DateRange> livePeriods)
        {
            var gradingPeriods = new Dictionary<DateRange, DateRange>();

            var livePeriodsArray = livePeriods
                .Distinct()
                .OrderBy(x => x.Beginning)
                .ToArray();

            var lastIndex = livePeriodsArray.Length - 1;

            for (var i = 0; i < livePeriodsArray.Length; i++)
            {
                var livePeriod = livePeriodsArray[i];

                var estimationBeginning = livePeriod.Ending.AddDays(-1 * Iteration.DAYS_FOR_ESTIMATION_BEFORE_ITERATION_END);

                var estimationEnding = i == lastIndex
                    ? livePeriod.Ending.AddDays(Iteration.DAYS_FOR_ESTIMATION_AFTER_LAST_ITERATION_END)
                    : livePeriodsArray[i + 1].Ending;

                if (estimationEnding < estimationBeginning)
                {
                    // Итерации по какой то причине имеют некорректные даты (периоды проведения итераций пересекаются)
                    // Чтобы не было ошибки, будем вычислять дату окончания периода оценивания как для последней итерации
                    estimationEnding = livePeriod.Ending.AddDays(Iteration.DAYS_FOR_ESTIMATION_AFTER_LAST_ITERATION_END);
                }

                gradingPeriods.Add(livePeriod, new DateRange(estimationBeginning, estimationEnding));
            }

            return gradingPeriods;
        }

        /// <summary>
        /// Проверка на возможность создания новой итерации в указанные сроки
        /// </summary>
        public bool IsItPossibleToCreateTheIterationAsync(DateRange dates)
        {
            return iterations
                .All(x => dates.Ending < x.Beginning || x.Ending < dates.Beginning);
        }

        /// <summary>
        /// Проверка на возможность назначить новые даты для заданной итерации
        /// </summary>
        public bool IsItPossibleToUpdateTheIterationDatesAsync(IterationId iterationId, DateRange dates)
        {
            return iterations
                .Where(x => x.Id != iterationId)
                .All(x => dates.Ending < x.Beginning || x.Ending < dates.Beginning);
        }

        /// <summary>
        /// Получить период для оценивания участников по итогам итерации
        /// </summary>
        public DateRange GetGradingPeriodForIteration(IterationId iterationId)
        {
            return GetIterationById(iterationId).GradingPeriod;
        }

        /// <summary>
        /// Проверить, завершены ли все итерации (в т.ч. досрочно)
        /// </summary>
        public bool IsIterationsCompleted()
        {
            if (GradingClosed)
            {
                return true;
            }

            if (iterations.Count == 0)
            {
                return true;
            }

            var today = DateOnly.FromDateTime(DateTime.Now);

            return Iterations.Last().Ending.AddDays(Iteration.DAYS_FOR_ESTIMATION_AFTER_LAST_ITERATION_END) < today;
        }

        public Iteration? GetLastIteration() => Iterations.LastOrDefault();

        /// <summary>
        /// Получить итерацию по ее идентификатору
        /// </summary>
        public Iteration GetIterationById(IterationId iterationId) => iterations.Single(x => x.Id == iterationId);

        public ActionAvailabilityResult IsItPossibleToChangeTask(TaskEntity task)
        {
            if (Completed)
            {
                return ActionAvailabilityResult.Unavailable(ERROR_PROJECT_IS_COMPLETED);
            }

            if (GradingClosed)
            {
                return ActionAvailabilityResult.Unavailable("Итерации проекта завершены досрочно");
            }

            var iteration = GetIterationById(task.IterationId);

            if (iteration.IsFinished)
            {
                return ActionAvailabilityResult.Unavailable("Итерация завершена");
            }

            return ActionAvailabilityResult.Available();
        }

        /// <summary>
        /// Может ли указанный пользователь создавать итерации?
        /// </summary>
        public ActionAvailabilityResult CanCreateIteration(IAuthenticatedUser user)
        {
            var hasPermission = user.IsAdmin || IsUserTheMainCurator(user.Guid);

            if (!hasPermission)
            {
                return ActionAvailabilityResult.Unavailable(ERROR_FORBIDDEN);
            }

            if (Completed)
            {
                return ActionAvailabilityResult.Unavailable(ERROR_PROJECT_IS_COMPLETED);
            }

            if (GradingClosed)
            {
                return ActionAvailabilityResult.Unavailable("Оценивание итераций досрочно завершено");
            }

            return ActionAvailabilityResult.Available();
        }

        /// <summary>
        /// Может ли указанный пользователь редактировать итерацию?
        /// </summary>
        /// <remarks>
        /// Редактирование: главный куратор во время действия итерации, админ сервиса - в любое время
        /// Редактирование невозможно, если закрыт период оценивания вручную или поставлена СОЭК
        /// </remarks>
        public ActionAvailabilityResult CanChangeIteration(IAuthenticatedUser user, Iteration iteration)
        {
            var hasPermission = user.IsAdmin || (IsUserTheMainCurator(user.Guid) && iteration.IsNotFinished);

            if (!hasPermission)
            {
                return ActionAvailabilityResult.Unavailable(ERROR_FORBIDDEN);
            }

            if (Completed)
            {
                return ActionAvailabilityResult.Unavailable(ERROR_PROJECT_IS_COMPLETED);
            }

            if (GradingClosed)
            {
                return ActionAvailabilityResult.Unavailable("Оценивание итераций досрочно завершено");
            }

            return ActionAvailabilityResult.Available();
        }

        /// <summary>
        /// Может ли указанный пользователь удалить итерацию?
        /// </summary>
        /// <remarks>
        /// Удаление: логика, как у редактирования, плюс в итерации не должно быть задач
        /// </remarks>
        public ActionAvailabilityResult CanDeleteIteration(IAuthenticatedUser user, Iteration iteration, bool hasTasks, bool hasGrades)
        {
            var hasPermission = user.IsAdmin || (IsUserTheMainCurator(user.Guid) && iteration.IsNotFinished);

            if (!hasPermission)
            {
                return ActionAvailabilityResult.Unavailable(ERROR_FORBIDDEN);
            }

            if (Completed)
            {
                return ActionAvailabilityResult.Unavailable(ERROR_PROJECT_IS_COMPLETED);
            }

            if (GradingClosed)
            {
                return ActionAvailabilityResult.Unavailable("Оценивание итераций досрочно завершено");
            }

            if (hasTasks)
            {
                return ActionAvailabilityResult.Unavailable("В итерации имеются задачи");
            }

            if (hasGrades)
            {
                return ActionAvailabilityResult.Unavailable("В итерации имеются оценки");
            }

            return ActionAvailabilityResult.Available();
        }

        /// <summary>
        /// Может ли указанный пользователь опубликовать результаты итерации?
        /// </summary>
        public ActionAvailabilityResult CanPublishIterationResults(IAuthenticatedUser user, Iteration iteration)
        {
            var hasPermission = user.IsAdmin || IsUserTheMainCurator(user.Guid) || IsUserTheTeamLeader(user.Guid) || IsUserTheAdministrator(user.Guid);

            if (!hasPermission)
            {
                return ActionAvailabilityResult.Unavailable(ERROR_FORBIDDEN);
            }

            if (Completed)
            {
                return ActionAvailabilityResult.Unavailable(ERROR_PROJECT_IS_COMPLETED);
            }

            if (!GetDocumentsFromTheIterationResultFolder(iteration.Id).Any())
            {
                return ActionAvailabilityResult.Unavailable("Отсутствуют документы для публикации");
            }

            var isFinished = GradingClosed || iteration.IsFinished;

            if (!isFinished)
            {
                return ActionAvailabilityResult.Unavailable("Итерация еще не завершена");
            }

            return ActionAvailabilityResult.Available();
        }

        /// <summary>
        /// Может ли указанный пользователь создавать задачи в итерации?
        /// </summary>
        public ActionAvailabilityResult CanCreateTask(IAuthenticatedUser user, Iteration iteration)
        {
            var hasPermission = user.IsAdmin || IsUserACurator(user.Guid) || IsUserAParticipant(user.Guid);

            if (!hasPermission)
            {
                return ActionAvailabilityResult.Unavailable(ERROR_FORBIDDEN);
            }

            if (Completed)
            {
                return ActionAvailabilityResult.Unavailable(ERROR_PROJECT_IS_COMPLETED);
            }

            if (GradingClosed || iteration.IsFinished)
            {
                return ActionAvailabilityResult.Unavailable("Итерация завершена");
            }

            return ActionAvailabilityResult.Available();
        }
    }
}
