using TeamProject.Core.Domain.Auth;

namespace TeamProject.Core.Domain.Entities
{
    public partial class ProjectInstance
    {
        /// <summary>
        /// Есть ли у пользователя право на просмотр данных
        /// </summary>
        public bool HasPermissionToView(IAuthenticatedUser user)
        {
            return user.IsReader || GetUserIds().Contains(user.Guid);
        }

        public bool HasPermissionToInviteExperts(IAuthenticatedUser user)
        {
            return user.IsAdmin || IsUserACurator(user.Guid);
        }

        public bool HasPermissionToPublishProjectResultDocuments(IAuthenticatedUser user)
        {
            return user.IsAdmin || IsUserTheMainCurator(user.Guid) || IsUserTheTeamLeader(user.Guid) || IsUserTheAdministrator(user.Guid);
        }

        public bool HasPermissionToCompleteProject(IAuthenticatedUser user)
        {
            return user.IsAdmin || IsUserTheMainCurator(user.Guid);
        }

        public bool HasPermissionToCloseGrading(IAuthenticatedUser user)
        {
            return IsUserTheMainCurator(user.Guid);
        }

#pragma warning disable IDE0079 // Remove unnecessary suppression
#pragma warning disable CA1822 // Mark members as static
        public bool HasPermissionToReOpenGrading(IAuthenticatedUser user)
        {
            return user.IsAdmin;
        }
#pragma warning restore CA1822 // Mark members as static
#pragma warning restore IDE0079 // Remove unnecessary suppression

        public bool HasPermissionToDownloadProtocol(IAuthenticatedUser user)
        {
            return user.IsReader || IsUserACurator(user.Guid) || IsUserAProgramHead(user.Guid);
        }

        public bool HasPermissionToApproveSite(IAuthenticatedUser user)
        {
            return user.IsAdmin || IsUserTheMainCurator(user.Guid) || IsUserTheMainProgramHead(user.Guid);
        }

        private bool HasPermissionToCreateOrChangeOrDeleteIndustryExpert(IAuthenticatedUser user)
        {
            return user.IsAdmin || IsUserTheMainCurator(user.Guid) || IsUserTheMainProgramHead(user.Guid);
        }

        public bool HasPermissionToCreateIndustryExpert(IAuthenticatedUser user) => HasPermissionToCreateOrChangeOrDeleteIndustryExpert(user);
        public bool HasPermissionToChangeIndustryExpert(IAuthenticatedUser user) => HasPermissionToCreateOrChangeOrDeleteIndustryExpert(user);
        public bool HasPermissionToDeleteIndustryExpert(IAuthenticatedUser user) => HasPermissionToCreateOrChangeOrDeleteIndustryExpert(user);

        private bool HasPermissionToUploadOrDeleteImagesForSite(IAuthenticatedUser user)
        {
            return user.IsAdmin || IsUserTheMainCurator(user.Guid) || IsUserTheTeamLeader(user.Guid) || IsUserTheAdministrator(user.Guid) || IsUserTheMainProgramHead(user.Guid);
        }

        public bool HasPermissionToUploadImagesForSite(IAuthenticatedUser user) => HasPermissionToUploadOrDeleteImagesForSite(user);
        public bool HasPermissionToDeleteImagesForSite(IAuthenticatedUser user) => HasPermissionToUploadOrDeleteImagesForSite(user);

        public bool HasPermissionToCreateMeeting(IAuthenticatedUser user)
        {
            return user.IsAdmin || IsUserACurator(user.Guid) || IsUserAnExpert(user.Guid) || IsUserAParticipant(user.Guid);
        }

        public bool HasPermissionToChangeMeeting(IAuthenticatedUser user, CalendarEvent meeting)
        {
            return user.IsAdmin || IsUserACurator(user.Guid) || ((IsUserAnExpert(user.Guid) || IsUserAParticipant(user.Guid)) && (meeting.CreatorId == user.Guid));
        }

        public bool HasPermissionToDeleteMeeting(IAuthenticatedUser user, CalendarEvent meeting)
        {
            return user.IsAdmin || IsUserACurator(user.Guid) || ((IsUserAnExpert(user.Guid) || IsUserAParticipant(user.Guid)) && (meeting.CreatorId == user.Guid));
        }

        public bool HasPermissionToChangeTask(IAuthenticatedUser user, TaskEntity task)
        {
            return user.IsAdmin || IsUserTheMainCurator(user.Guid) || IsUserTheTeamLeader(user.Guid) || ((IsUserACurator(user.Guid) || IsUserAParticipant(user.Guid)) && (task.CreatorId == user.Guid));
        }

        public bool HasPermissionToDeleteTask(IAuthenticatedUser user, TaskEntity task)
        {
            return user.IsAdmin || IsUserTheMainCurator(user.Guid) || IsUserTheTeamLeader(user.Guid) || ((IsUserACurator(user.Guid) || IsUserAParticipant(user.Guid)) && (task.CreatorId == user.Guid));
        }

        public bool HasPermissionToCreateTaskComment(IAuthenticatedUser user)
        {
            return user.IsAdmin || IsUserACurator(user.Guid) || IsUserAnExpert(user.Guid) || IsUserAParticipant(user.Guid);
        }

        public bool HasPermissionToSaveProjectProtection(IAuthenticatedUser user)
        {
            return user.IsAdmin || IsUserTheMainCurator(user.Guid) || IsUserTheMainProgramHead(user.Guid);
        }
    }
}
