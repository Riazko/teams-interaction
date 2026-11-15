using TeamProject.Core.Domain.Contracts;
using TeamProject.Core.Domain.Services;
using TeamProject.Domain.ValueObjects.Period;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Subgroup;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Users.Contract.Models;

namespace TeamProject.Core.Domain.Entities
{
    public class Subgroup : IHasUserDetails
    {
        private Subgroup()
        {
            // EF
        }

        public Subgroup(SubgroupId id, EduPeriod eduPeriod, ProjectId projectId, ThematicGroupId thematicGroupId, ProjectInstance instance)
        {
            Id = id;
            EduYear = eduPeriod.Year;
            EduTerm = eduPeriod.Term;

            ProjectId = projectId;
            ThematicGroupId = thematicGroupId;

            InstanceId = instance.Id;
            InstanceNumber = instance.Number;

            CreatedAt = DateTime.UtcNow;
        }

        public SubgroupId Id { get; private set; } = null!;

        public DateTime CreatedAt { get; private set; }

        public EduYear EduYear { get; private set; } = null!;

        public EduTerm EduTerm { get; private set; } = null!;

        public ProjectId ProjectId { get; private set; } = null!;

        public ThematicGroupId ThematicGroupId { get; private set; } = null!;

        public InstanceNumber InstanceNumber { get; private set; } = null!;

        public UserGuid? CreatorId { get; private set; }

        public UserGuid? CuratorId { get; private set; }

        public bool IsCompleted { get; private set; }

        public short? ExpertsScore { get; private set; }

        public InstanceId InstanceId { get; private set; } = null!;


        public Subgroup SetEduPeriod(EduPeriod eduPeriod)
        {
            EduYear = eduPeriod.Year;
            EduTerm = eduPeriod.Term;

            return this;
        }

        public Subgroup SetProjectAndThematicGroupIds(ProjectId projectId, ThematicGroupId thematicGroupId)
        {
            ProjectId = projectId;
            ThematicGroupId = thematicGroupId;

            return this;
        }

        public Subgroup SetInstance(ProjectInstance instance)
        {
            InstanceId = instance.Id;
            InstanceNumber = instance.Number;

            return this;
        }

        public Subgroup SetCreator(UserGuid userGuid)
        {
            CreatorId = userGuid;

            return this;
        }

        public Subgroup SetCurator(UserGuid userGuid)
        {
            CuratorId = userGuid;

            return this;
        }

        public Subgroup RemoveCurator()
        {
            CuratorId = null;

            return this;
        }

        public Subgroup SetExpertsScore(short? score)
        {
            if (score.HasValue)
            {
                if (score.Value < 0 || 100 < score)
                {
                    throw new ArgumentException("Score must be greater or equal than 0 and less or equal than 100", nameof(score));
                }
            }

            ExpertsScore = score;

            return this;
        }

        private IUserDetailsAccessor? userDetailsAccessor;

        public void InjectService(IUserDetailsAccessor userDetailsAccessor) => this.userDetailsAccessor = userDetailsAccessor;

        /// <summary>
        /// Получить сведения о создателе
        /// </summary>
        public async Task<PersonDetails> GetCreatorAsync(CancellationToken cancellationToken = default)
        {
            if (userDetailsAccessor is null)
            {
                throw new InvalidOperationException("Модуль \"Пользователи\" не инициализирован");
            }

            if (CreatorId is not null)
            {
                return await userDetailsAccessor.GetAsync(CreatorId, cancellationToken);
            }
            else
            {
                throw new InvalidOperationException("Идентификатор пользователя не указан");
            }
        }

        /// <summary>
        /// Получить сведения о кураторе
        /// </summary>
        public async Task<PersonDetails> GetCuratorAsync(CancellationToken cancellationToken = default)
        {
            if (userDetailsAccessor is null)
            {
                throw new InvalidOperationException("Модуль \"Пользователи\" не инициализирован");
            }

            if (CuratorId is not null)
            {
                return await userDetailsAccessor.GetAsync(CuratorId, cancellationToken);
            }
            else
            {
                throw new InvalidOperationException("Идентификатор пользователя не указан");
            }
        }
    }
}
