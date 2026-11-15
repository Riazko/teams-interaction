using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Domain.ValueObjects.Student;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.Core.Domain.Entities
{
    public partial class ProjectInstance
    {
        public bool IsUserTheMainCurator(UserGuid userId)
        {
            var isUserTheMainCurator = ThematicGroups.Main.CuratorId is not null && ThematicGroups.Main.CuratorId == userId;

            if (Project.ExternalCuratorId is not null)
            {
                // Для проектов с внешним куратором роль куратора также получает и РОП
                return isUserTheMainCurator || IsUserTheMainProgramHead(userId);
            }
            else
            {
                return isUserTheMainCurator;
            }
        }

        public bool IsUserACurator(UserGuid userId)
        {
            var isUserTheMainCurator = ThematicGroups.Main.CuratorId is not null && ThematicGroups.Main.CuratorId == userId;
            var isUserAnAdditionalCurator = ThematicGroups.Additional.Any(tg => tg.CuratorId is not null && tg.CuratorId == userId);

            if (Project.ExternalCuratorId is not null)
            {
                // Для проектов с внешним куратором роль куратора также получает и РОП
                return isUserTheMainCurator || isUserAnAdditionalCurator || IsUserAProgramHead(userId);
            }
            else
            {
                return isUserTheMainCurator || isUserAnAdditionalCurator;
            }
        }

        public bool IsUserTheCuratorOfTheThematicGroup(UserGuid userId, ThematicGroupId thematicGroupId)
        {
            var thematicGroup = GetThematicGroupById(thematicGroupId);

            if (thematicGroup is null)
            {
                return false;
            }

            var isUserTheCurator = thematicGroup.CuratorId is not null && thematicGroup.CuratorId == userId;

            if (Project.ExternalCuratorId is not null)
            {
                // Для проектов с внешним куратором роль куратора также получает и РОП
                return isUserTheCurator || thematicGroup.Program.ManagerId is not null && thematicGroup.Program.ManagerId == userId || thematicGroup.Program.AssistantIds.Contains(userId);
            }
            else
            {
                return isUserTheCurator;
            }
        }

        public bool IsUserTheMainProgramHead(UserGuid userId)
        {
            return ThematicGroups.Main.Program.ManagerId is not null && ThematicGroups.Main.Program.ManagerId == userId || ThematicGroups.Main.Program.AssistantIds.Contains(userId);
        }

        public bool IsUserAProgramHead(UserGuid userId)
        {
            return IsUserTheMainProgramHead(userId) || ThematicGroups.Additional.Any(tg => tg.Program.ManagerId is not null && tg.Program.ManagerId == userId || tg.Program.AssistantIds.Contains(userId));
        }

        public bool IsUserAParticipant(UserGuid userId)
        {
            return ThematicGroups.Main.Students.Any(p => p.UserGuid == userId) || ThematicGroups.Additional.Any(tg => tg.Students.Any(p => p.UserGuid == userId));
        }

        public bool IsUserTheTeamLeader(UserGuid userId)
        {
            return ThematicGroups.Main.Students.Any(p => p.UserGuid == userId && p.IsTeamLeader()) || ThematicGroups.Additional.Any(tg => tg.Students.Any(p => p.UserGuid == userId && p.IsTeamLeader()));
        }

        public bool IsUserTheAdministrator(UserGuid userId)
        {
            return ThematicGroups.Main.Students.Any(p => p.UserGuid == userId && p.IsTeamAdmin()) || ThematicGroups.Additional.Any(tg => tg.Students.Any(p => p.UserGuid == userId && p.IsTeamAdmin()));
        }

        public bool IsUserTheParticipantOfTheThematicGroup(UserGuid userId, ThematicGroupId thematicGroupId)
        {
            var thematicGroup = GetThematicGroupById(thematicGroupId);

            if (thematicGroup is null)
            {
                return false;
            }

            return thematicGroup.Students.Any(p => p.UserGuid == userId);
        }

        public bool IsUserAnExpert(UserGuid userId) => Experts.Any(x => x.PersonId == userId.Value);

        public bool IsUserTheCustomer(UserGuid userId) => Project.CustomerUserGuid == userId;

        /// <summary>
        /// Проверка на то, является ли заданный пользователь куратором у заданного студента
        /// </summary>
        public bool IsUserTheCuratorOfTheStudent(UserGuid userId, StudentId studentId)
        {
            foreach (var student in ThematicGroups.Main.Students)
            {
                if (student.StudentId == studentId)
                {
                    return IsUserTheCuratorOfTheThematicGroup(userId, ThematicGroups.Main.Id);
                }
            }

            foreach (var tgroup in ThematicGroups.Additional)
            {
                foreach (var student in tgroup.Students)
                {
                    if (student.StudentId == studentId)
                    {
                        return IsUserTheCuratorOfTheThematicGroup(userId, tgroup.Id);
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// Получить название роли заданного пользователя в проекте. Используется при публикации итоговых документов
        /// </summary>
        public string? GetUserRoleTitle(UserGuid userId)
        {
            if (IsUserACurator(userId))
            {
                return "Куратор";
            }
            else if (IsUserTheTeamLeader(userId))
            {
                return "Руководитель";
            }

            return null;
        }
    }
}
