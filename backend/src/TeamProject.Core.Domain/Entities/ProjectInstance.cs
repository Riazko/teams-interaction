using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.Contracts;
using TeamProject.Core.Domain.Results;
using TeamProject.Core.Domain.Services;
using TeamProject.Domain.Events;
using TeamProject.Domain.ValueObjects.GitLab;
using TeamProject.Domain.ValueObjects.Period;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Shared;

namespace TeamProject.Core.Domain.Entities
{
    /// <summary>
    /// Экземпляр проекта
    /// </summary>
    public partial class ProjectInstance : Entity, IHasUserDetails, IEntityWithGrainFactory
    {
        private const string ERROR_PROJECT_IS_COMPLETED = "Проект завершен";
        private const string ERROR_PROJECT_IS_NOT_COMPLETED = "Проект не завершен";
        private const string ERROR_FORBIDDEN = "Для Вашей роли в проекте это действие недоступно";

        private ProjectInstance()
        {
            // EF
        }

        /// <summary>
        /// Создать новый экземпляр проекта
        /// </summary>
        /// <param name="projectId">Идентификатор проекта (ЛКП)</param>
        /// <param name="number">Номер экземпляра (ИТС)</param>
        public static ProjectInstance Create(ProjectId projectId, InstanceNumber number, EduPeriod eduPeriod, ProjectKind projectKind, ThematicGroupId mainThematicGroupId)
        {
            var instance = new ProjectInstance()
            {
                Id = new InstanceId(),
                ProjectId = projectId,
                Number = number,
                CreatedAt = DateTime.UtcNow,
                EduYear = eduPeriod.Year,
                EduTerm = eduPeriod.Term,
                Kind = projectKind,
                Completed = false,
                MainThematicGroupId = mainThematicGroupId,
            };
            instance.AddDomainEvent(new ProjectInstanceCreated(instance.Id, instance.ProjectId, instance.Number));

            return instance;
        }

        private IUserDetailsAccessor? userDetailsAccessor;

        public void InjectService(IUserDetailsAccessor userDetailsAccessor) => this.userDetailsAccessor = userDetailsAccessor;

        private IGrainFactory? grainFactory;

        public void InjectGrainFactory(IGrainFactory grainFactory) => this.grainFactory = grainFactory;

        /// <summary>
        /// Идентификатор сущности
        /// </summary>
        public InstanceId Id { get; private set; } = null!;

        /// <summary>
        /// Идентификатор паспорта проекта
        /// </summary>
        public ProjectId ProjectId { get; private set; } = null!;

        /// <summary>
        /// Дата и время создания
        /// </summary>
        public DateTime? CreatedAt { get; private set; } = null!;

        /// <summary>
        /// Учебный год
        /// </summary>
        public EduYear EduYear { get; private set; } = null!;

        /// <summary>
        /// Учебный семестр
        /// </summary>
        public EduTerm EduTerm { get; private set; } = null!;

        public EduPeriod EduPeriod => new(EduYear, EduTerm);

        public void SetEduPeriod(EduPeriod eduPeriod)
        {
            EduYear = eduPeriod.Year;
            EduTerm = eduPeriod.Term;
        }

        /// <summary>
        /// Тип проекта
        /// </summary>
        public ProjectKind Kind { get; private set; } = null!;

        public void SetProjectKind(ProjectKind kind) => Kind = kind;

        /// <summary>
        /// Номер экземпляра
        /// </summary>
        public InstanceNumber Number { get; private set; } = null!;

        /// <summary>
        /// Проект
        /// </summary>
        public ProjectEntity Project { get; private set; } = null!;

        #region Тематические группы проекта

        /// <summary>
        /// Идентификатор основной тематической группы проекта
        /// </summary>
        public ThematicGroupId MainThematicGroupId { get; private set; } = null!;

        private string? additionalThematicGroupIds;

        /// <summary>
        /// Идентификаторы дополнительных тематических групп проекта
        /// </summary>
        public IReadOnlyCollection<ThematicGroupId> AdditionalThematicGroupIds => InternalAdditionalThematicGroupIds;

        private HashSet<ThematicGroupId> InternalAdditionalThematicGroupIds
        {
            get
            {
                if (string.IsNullOrEmpty(additionalThematicGroupIds))
                {
                    return [];
                }
                else
                {
                    return [.. additionalThematicGroupIds.Split(',').Select(x => new ThematicGroupId(int.Parse(x)))];
                }
            }
            set
            {
                additionalThematicGroupIds = value.Count != 0 ? string.Join(',', value.Select(x => x.Value).Order()) : null;
            }
        }

        public void SetMainThematicGroupId(ThematicGroupId thematicGroupId)
        {
            MainThematicGroupId = thematicGroupId;
        }

        public void AddAdditionalThematicGroupId(ThematicGroupId thematicGroupId)
        {
            var x = InternalAdditionalThematicGroupIds.ToHashSet();

            x.Add(thematicGroupId);

            InternalAdditionalThematicGroupIds = x;
        }

        public void RemoveAdditionalThematicGroupId(ThematicGroupId thematicGroupId)
        {
            var x = InternalAdditionalThematicGroupIds.ToHashSet();

            x.Remove(thematicGroupId);

            InternalAdditionalThematicGroupIds = x;
        }

        public void ClearAdditionalThematicGroupIds()
        {
            InternalAdditionalThematicGroupIds = [];
        }

        #endregion

        #region Завершение оценивания последней итерации досрочно

        /// <summary>
        /// Возможность оценивания участников принудительно закрыта, несмотря на даты итераций
        /// </summary>
        public bool GradingClosed { get; private set; }

        /// <summary>
        /// Дата и время досрочного закрытия периода оценивания
        /// </summary>
        public DateTime? GradingClosedAt { get; private set; }

        /// <summary>
        /// Досрочно закрыть оценивание итераций
        /// </summary>
        public void CloseGrading()
        {
            GradingClosed = true;
            GradingClosedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Открыть досрочно закрытое оценивание итераций
        /// </summary>
        public Result ReOpenGrading(IAuthenticatedUser user)
        {
            if (!HasPermissionToReOpenGrading(user))
            {
                return Result.Failure(ERROR_FORBIDDEN);
            }

            if (Completed)
            {
                return Result.Failure(ERROR_PROJECT_IS_COMPLETED);
            }

            if (Iterations.Count == 0)
            {
                return Result.Failure("В проекте отсутствуют итерации");
            }

            if (!GradingClosed)
            {
                return Result.Failure("Период оценивания не был досрочно завершен");
            }

            GradingClosed = false;
            GradingClosedAt = null;

            return Result.Success();
        }

        #endregion

        /// <summary>
        /// Идентификатор группы в GitLab
        /// </summary>
        public GitLabGroupId? GitLabGroupId { get; set; }
    }
}
