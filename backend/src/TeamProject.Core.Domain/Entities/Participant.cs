using TeamProject.Core.Domain.Contracts;
using TeamProject.Core.Domain.Services;
using TeamProject.Domain.Events;
using TeamProject.Domain.ValueObjects.Participant;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Student;
using TeamProject.Domain.ValueObjects.Subgroup;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Users.Contract.Models;
using TeamProject.Shared;

namespace TeamProject.Core.Domain.Entities
{
    /// <summary>
    /// Участник команды проекта (студент)
    /// </summary>
    public class Participant : Entity, IHasUserDetails
    {
        private const string ROLE_MEMBER = "Член команды";
        private const string ROLE_TEAM_LEADER = "Руководитель";
        private const string ROLE_ADMINISTRATOR = "Администратор";

        private Participant()
        {
            // EF
        }

        public Participant(InstanceId instanceId, UserGuid userGuid, StudentId studentId, ThematicGroupId thematicGroupId, SubgroupId subgroupId, StudentGroupId groupId, string groupName)
        {
            InstanceId = instanceId;
            UserGuid = userGuid;
            StudentId = studentId;
            ThematicGroupId = thematicGroupId;
            SubgroupId = subgroupId;
            GroupId = groupId;
            GroupName = groupName;

            CreatedAt = DateTime.UtcNow;
        }

        public ParticipantId Id { get; private set; } = null!;

        public DateTime CreatedAt { get; private set; }

        public InstanceId InstanceId { get; private set; } = null!;

        public ThematicGroupId ThematicGroupId { get; private set; } = null!;

        public SubgroupId SubgroupId { get; private set; } = null!;

        public StudentId StudentId { get; private set; } = null!;

        public UserGuid UserGuid { get; private set; } = null!;

        public StudentGroupId GroupId { get; private set; } = null!;

        public string GroupName { get; private set; } = null!;

        public string? RunpId { get; private set; }

        public string? Role { get; private set; }

        public string? CompetencyBasedRole { get; private set; }

        /// <summary>
        /// Является ли администратором проекта со стороны студентов
        /// </summary>
        public bool IsTeamAdmin() => Role == ROLE_ADMINISTRATOR;

        /// <summary>
        /// Является ли руководителем проекта со стороны студентов
        /// </summary>
        public bool IsTeamLeader() => Role == ROLE_TEAM_LEADER;

        /// <summary>
        /// Обновить идентификатор подгруппы ИТС, в которой числится студент (участник проекта)
        /// </summary>
        public Participant SetSubgroupId(SubgroupId subgroupId)
        {
            SubgroupId = subgroupId;

            return this;
        }

        /// <summary>
        /// Обновить идентификатор тематической группы, в которой числится студент (участник проекта)
        /// </summary>
        public Participant SetThematicGroupId(ThematicGroupId thematicGroupId)
        {
            ThematicGroupId = thematicGroupId;

            return this;
        }

        /// <summary>
        /// Обновить информацию об академической группе студента (участника проекта)
        /// </summary>
        public Participant SetGroupInfo(StudentGroupId groupId, string groupName)
        {
            GroupId = groupId;
            GroupName = groupName;

            return this;
        }

        /// <summary>
        /// Обновить информацию о месте хранения итоговой оценки за проект
        /// </summary>
        public Participant SetRunpId(string? runpId)
        {
            RunpId = runpId;

            return this;
        }

        /// <summary>
        /// Обновить роль студента в проекте
        /// </summary>
        public void SetRole(string? newRole)
        {
            if (string.IsNullOrWhiteSpace(newRole) || newRole.Equals("Не выбрано", StringComparison.OrdinalIgnoreCase))
            {
                newRole = null;
            }

            if (newRole is not null && newRole != ROLE_MEMBER && newRole != ROLE_ADMINISTRATOR && newRole != ROLE_TEAM_LEADER)
            {
                throw new ArgumentException("Unknown student role");
            }

            var oldRole = Role;

            if (newRole != oldRole)
            {
                Role = newRole;

                AddDomainEvent(new ParticipantRoleChanged(Id, oldRole, newRole));

                if (newRole == ROLE_TEAM_LEADER)
                {
                    AddDomainEvent(new ParticipantBecameTeamLeader(Id));
                }
            }
        }

        public void SetCompetencyBasedRole(string? newRole, bool isNew = false)
        {
            if (string.IsNullOrWhiteSpace(newRole) || newRole.Equals("Не выбрано", StringComparison.OrdinalIgnoreCase))
            {
                CompetencyBasedRole = null;
            }
            else
            {
                CompetencyBasedRole = newRole;

                if (isNew)
                {
                    AddDomainEvent(new CompetencyBasedRoleCreated(ThematicGroupId, newRole));
                }
            }
        }

        private IUserDetailsAccessor? userDetailsAccessor;

        public void InjectService(IUserDetailsAccessor userDetailsAccessor) => this.userDetailsAccessor = userDetailsAccessor;

        /// <summary>
        /// Получить сведения о персоне
        /// </summary>
        public async Task<PersonDetails> GetPersonAsync(CancellationToken cancellationToken = default)
        {
            if (userDetailsAccessor is null)
            {
                throw new InvalidOperationException("Модуль \"Пользователи\" не инициализирован");
            }

            return await userDetailsAccessor.GetAsync(UserGuid, cancellationToken);
        }
    }
}
