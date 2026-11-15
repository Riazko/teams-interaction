using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.Results;

namespace TeamProject.Core.Domain.Entities
{
    public partial class ProjectInstance
    {
        public ActionAvailabilityResult CanCreateDiscussionMessage(IAuthenticatedUser user)
        {
            var hasPermission = user.IsAdmin || IsUserACurator(user.Guid) || IsUserAParticipant(user.Guid) || IsUserAnExpert(user.Guid);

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

        public ActionAvailabilityResult CanDeleteDiscussionMessage(IAuthenticatedUser user, DiscussionMessage message)
        {
            var hasPermission = user.IsAdmin || ((IsUserACurator(user.Guid) || IsUserAParticipant(user.Guid) || IsUserAnExpert(user.Guid)) && (message.CreatorId == user.Guid));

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
