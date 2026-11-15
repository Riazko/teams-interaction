using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.Results;
using TeamProject.Core.Domain.Services;
using TeamProject.Domain.Events;
using TeamProject.Domain.ValueObjects.Organization;
using TeamProject.Domain.ValueObjects.Participant;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Domain.ValueObjects.Student;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Users.Contract.Models;

namespace TeamProject.Core.Domain.Entities
{
    public partial class ProjectInstance
    {
        private readonly List<Subgroup> subgroups = [];

        /// <summary>
        /// Подгруппы ИТС
        /// </summary>
        [Obsolete("Для манипуляций с подгруппами нужно использовать соответствующие методы")]
        public IReadOnlyCollection<Subgroup> Subgroups => subgroups.AsReadOnly();

        private readonly List<Participant> students = [];

        /// <summary>
        /// Получить всех студентов
        /// </summary>
        [Obsolete("Вместо этого свойства нужно использовать метод GetParticipants()")]
        public IReadOnlyCollection<Participant> Students => students.AsReadOnly();

        private readonly List<ProjectInstanceExpertEntity> experts = [];

        /// <summary>
        /// Эксперты экземпляра проекта
        /// </summary>
        public IReadOnlyCollection<ProjectInstanceExpertEntity> Experts => experts.AsReadOnly();

        public ProjectInstanceExpertEntity AddExpert(UserGuid userGuid, OrganizationId organizationId, string organizationName)
        {
            var expert = new ProjectInstanceExpertEntity(Id, userGuid, organizationId, organizationName);

            experts.Add(expert);

            return expert;
        }

        public void RemoveExpert(Guid personId)
        {
            var expert = experts.SingleOrDefault(x => x.PersonId == personId);

            if (expert is not null)
            {
                experts.Remove(expert);
            }
        }

        private readonly List<ProjectInstanceExpertInviteEntity> invitedExperts = [];

        /// <summary>
        /// Приглашенные (но не факт, что согласившиеся) эксперты
        /// </summary>
        public IReadOnlyCollection<ProjectInstanceExpertInviteEntity> InvitedExperts => invitedExperts.AsReadOnly();

        /// <summary>
        /// Пригласить эксперта. Если этот пользователь уже приглашен, ничего не делать.
        /// </summary>
        public void InviteExpert(Guid personId)
        {
            if (!invitedExperts.Any(x => x.UserId == personId))
            {
                invitedExperts.Add(new ProjectInstanceExpertInviteEntity(Id, personId));

                AddDomainEvent(new ExpertInvited(Id, new UserGuid(personId)));
            }
        }

        /// <summary>
        /// Получить студента-участника по его идентификатору
        /// </summary>
        public Participant GetParticipantById(ParticipantId participantId) => GetParticipants().Single(x => x.Id == participantId);

        /// <summary>
        /// Получить подгруппы, которые содержат студентов
        /// </summary>
        private IEnumerable<Subgroup> GetSubgroupsWithStudents()
        {
            var subgroupIds = GetParticipants()
                .Select(x => x.SubgroupId)
                .Distinct();

            return subgroups
                .Where(x => subgroupIds.Contains(x.Id));
        }

        private static UserGuid? GetITSCuratorId(IEnumerable<Subgroup> subgroups, ThematicGroupId thematicGroupId)
        {
            try
            {
                return subgroups
                    .Where(x => x.ThematicGroupId == thematicGroupId)
                    .Where(x => x.CuratorId != null)
                    .Select(x => x.CuratorId)
                    .Distinct()
                    .SingleOrDefault();
            }
            catch
            {
                return null;
            }
        }

        public record ProjectInstanceThematicGroup(ThematicGroupId Id, EduProgram Program, UserGuid? CuratorId, IEnumerable<Participant> Students)
        {
            private IUserDetailsAccessor? userDetailsAccessor;

            public void InjectService(IUserDetailsAccessor userDetailsAccessor) => this.userDetailsAccessor = userDetailsAccessor;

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

        public record ProjectInstanceThematicGroups(ProjectInstanceThematicGroup Main, IEnumerable<ProjectInstanceThematicGroup> Additional);

        public ProjectInstanceThematicGroups ThematicGroups
        {
            get
            {
                var mTGroup = Project.ThematicGroups.Single(x => x.IsMain);

                var mTGroupCurator = Project.ExternalCuratorId ?? GetITSCuratorId(subgroups, mTGroup.Id);

                var mProgram = mTGroup.Program;

                if (Kind == ProjectKind.CORE)
                {
                    var tg = new ProjectInstanceThematicGroup(mTGroup.Id, mProgram, mTGroupCurator, students);

                    if (userDetailsAccessor is not null)
                    {
                        tg.InjectService(userDetailsAccessor);
                    }

                    return new ProjectInstanceThematicGroups(tg, []);
                }
                else
                {
                    var mainThematicGroupStudents = students.Where(x => x.ThematicGroupId == mTGroup.Id);

                    var aggregateThematicGroupMain = new ProjectInstanceThematicGroup(mTGroup.Id, mProgram, mTGroupCurator, mainThematicGroupStudents);

                    if (userDetailsAccessor is not null)
                    {
                        aggregateThematicGroupMain.InjectService(userDetailsAccessor);
                    }

                    var aggregateThematicGroupsAdditional = new List<ProjectInstanceThematicGroup>();

                    // TODO: обработать случай ошибочных исходных данных - монопрограммный проект с несколькими тематическими группами
                    // Выяснить, как именно: например, не обрабатывать в таком случае дополнительные тематические группы?

                    foreach (var tGroup in Project.ThematicGroups.Where(x => !x.IsMain))
                    {
                        var tGroupCurator = Project.ExternalCuratorId ?? GetITSCuratorId(subgroups, tGroup.Id);

                        var tgStudents = students.Where(x => x.ThematicGroupId == tGroup.Id);

                        var additionalTG = new ProjectInstanceThematicGroup(tGroup.Id, tGroup.Program, tGroupCurator, tgStudents);

                        if (userDetailsAccessor is not null)
                        {
                            additionalTG.InjectService(userDetailsAccessor);
                        }

                        aggregateThematicGroupsAdditional.Add(additionalTG);
                    }

                    return new ProjectInstanceThematicGroups(aggregateThematicGroupMain, aggregateThematicGroupsAdditional);
                }
            }
        }

        private ProjectInstanceThematicGroup? GetThematicGroupById(ThematicGroupId thematicGroupId)
        {
            return ThematicGroups.Main.Id == thematicGroupId ? ThematicGroups.Main : ThematicGroups.Additional.FirstOrDefault(tg => tg.Id == thematicGroupId);
        }

        /// <summary>
        /// Получить идентификаторы всех пользователей экземпляра проекта
        /// </summary>
        public IEnumerable<UserGuid> GetUserIds()
        {
            var userIds = new HashSet<UserGuid>();

            if (ThematicGroups.Main.CuratorId is not null)
            {
                userIds.Add(ThematicGroups.Main.CuratorId);
            }

            if (ThematicGroups.Main.Program.ManagerId is not null)
            {
                userIds.Add(ThematicGroups.Main.Program.ManagerId);
            }

            foreach (var userId in ThematicGroups.Main.Program.AssistantIds)
            {
                userIds.Add(userId);
            }

            foreach (var student in ThematicGroups.Main.Students)
            {
                userIds.Add(student.UserGuid);
            }

            foreach (var thematicGroup in ThematicGroups.Additional)
            {
                if (thematicGroup.CuratorId is not null)
                {
                    userIds.Add(thematicGroup.CuratorId);
                }

                if (thematicGroup.Program.ManagerId is not null)
                {
                    userIds.Add(thematicGroup.Program.ManagerId);
                }

                foreach (var userId in thematicGroup.Program.AssistantIds)
                {
                    userIds.Add(userId);
                }

                foreach (var student in thematicGroup.Students)
                {
                    userIds.Add(student.UserGuid);
                }
            }

            foreach (var expert in Experts)
            {
                userIds.Add(new UserGuid(expert.PersonId));
            }

            if (Publication is not null)
            {
                userIds.Add(Publication.CreatorId);
            }

            foreach (var iteration in iterations)
            {
                if (iteration.PublisherId is not null)
                {
                    userIds.Add(iteration.PublisherId);
                }
            }

            if (Project.CustomerUserGuid is not null)
            {
                userIds.Add(Project.CustomerUserGuid);
            }

            return userIds;
        }

        /// <summary>
        /// Получить участников (студентов) всех тематических групп экземпляра проекта
        /// </summary>
        public IEnumerable<Participant> GetParticipants()
        {
            // students.Where(x => x.ThematicGroupId == MainThematicGroupId || AdditionalThematicGroupIds.Contains(x.ThematicGroupId));

            var participants = new List<Participant>();

            participants.AddRange(ThematicGroups.Main.Students);

            foreach (var thematicGroup in ThematicGroups.Additional)
            {
                participants.AddRange(thematicGroup.Students);
            }

            return participants;
        }

        /// <summary>
        /// Проверка наличия студента с заданным идентификатором в числе участников проекта
        /// </summary>
        public bool HasStudent(StudentId studentId) => GetParticipants().Any(x => x.StudentId == studentId);

        /// <summary>
        /// Получить связку идентификатор пользователя -> идентификатор студента
        /// </summary>
        public IDictionary<UserGuid, StudentId> GetUserToStudentMapping()
        {
            // .ToDictionary() не подходит, так как бросает исключение при повторе ключа

            var userToStudentMapping = new Dictionary<UserGuid, StudentId>();

            foreach (var student in GetParticipants())
            {
                userToStudentMapping.TryAdd(student.UserGuid, student.StudentId);
            }

            return userToStudentMapping;
        }

        /// <summary>
        /// Получить студентов для заданного куратора. Учитывая случай внешнего куратора.
        /// </summary>
        public IEnumerable<Participant> GetStudentsForCurator(UserGuid curatorId)
        {
            if (Project.ExternalCuratorId is not null)
            {
                return GetParticipants();
            }

            var students = new List<Participant>();

            if (ThematicGroups.Main.CuratorId is not null && ThematicGroups.Main.CuratorId == curatorId)
            {
                students.AddRange(ThematicGroups.Main.Students);
            }

            foreach (var thematicGroup in ThematicGroups.Additional)
            {
                if (thematicGroup.CuratorId is not null && thematicGroup.CuratorId == curatorId)
                {
                    students.AddRange(thematicGroup.Students);
                }
            }

            return students;
        }

        /// <summary>
        /// Получить сведения о пользователе, являющимся куратором у заданного студента.
        /// </summary>
        public UserGuid? GetCuratorOfStudent(StudentId studentId)
        {
            if (ThematicGroups.Main.Students.Any(x => x.StudentId == studentId))
            {
                if (ThematicGroups.Main.CuratorId is not null)
                {
                    return ThematicGroups.Main.CuratorId;
                }
            }

            foreach (var thematicGroup in ThematicGroups.Additional)
            {
                if (thematicGroup.Students.Any(x => x.StudentId == studentId))
                {
                    if (thematicGroup.CuratorId is not null)
                    {
                        return thematicGroup.CuratorId;
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// Получить идентификатор тематической группы для заданного участника
        /// </summary>
        /// <returns>Идентификатор тематической группы, либо null, если участник не принадлежит данному экземпляру проекта</returns>
        public ThematicGroupId? GetThematicGroupForParticipant(ParticipantId participantId)
        {
            if (ThematicGroups.Main.Students.Any(x => x.Id == participantId))
            {
                return ThematicGroups.Main.Id;
            }

            foreach (var thematicGroup in ThematicGroups.Additional)
            {
                if (thematicGroup.Students.Any(x => x.Id == participantId))
                {
                    return thematicGroup.Id;
                }
            }

            return null;
        }

        public ActionAvailabilityResult CanChangeParticipantRole(IAuthenticatedUser user)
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

            return ActionAvailabilityResult.Available();
        }

        /// <summary>
        /// Возможность менять компетентностную роль участника
        /// </summary>
        /// <remarks>
        /// - в межпрограммном проекте главный куратор может изменять компетентностные роли по всем ОП
        /// - в межпрограммном проекте дополнительный куратор может изменять компетентностные роли только по своей ОП
        /// </remarks>
        public ActionAvailabilityResult CanChangeParticipantCompetencyBasedRole(IAuthenticatedUser user, Participant participant)
        {
            var hasPermission = user.IsAdmin || IsUserTheMainCurator(user.Guid) || IsUserTheCuratorOfTheThematicGroup(user.Guid, participant.ThematicGroupId);

            if (!hasPermission)
            {
                return ActionAvailabilityResult.Unavailable(ERROR_FORBIDDEN);
            }

            if (Completed)
            {
                return ActionAvailabilityResult.Unavailable(ERROR_PROJECT_IS_COMPLETED);
            }

            return ActionAvailabilityResult.Available();
        }

#pragma warning disable CA1822 // Mark members as static
        public ActionAvailabilityResult CanUnlockTeam(IAuthenticatedUser user)
        {
            return user.Permissions.HasFlag(UserPermissions.Admin) ? ActionAvailabilityResult.Available() : ActionAvailabilityResult.Unavailable(ERROR_FORBIDDEN);
        }
#pragma warning restore CA1822 // Mark members as static

        public ActionAvailabilityResult CanInviteExperts(IAuthenticatedUser user)
        {
            var hasPermission = user.IsAdmin || IsUserACurator(user.Guid);

            if (!hasPermission)
            {
                return ActionAvailabilityResult.Unavailable(ERROR_FORBIDDEN);
            }

            if (Completed)
            {
                return ActionAvailabilityResult.Unavailable(ERROR_PROJECT_IS_COMPLETED);
            }

            return ActionAvailabilityResult.Available();
        }
    }
}
