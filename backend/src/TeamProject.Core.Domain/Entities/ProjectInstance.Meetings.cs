using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.Results;
using TeamProject.Modules.Protections.Contract;
using TeamProject.Modules.Protections.Contract.Models;
using TeamProject.Modules.Users.Contract.Models;

namespace TeamProject.Core.Domain.Entities
{
    public partial class ProjectInstance
    {
        public ActionAvailabilityResult CanCreateMeeting(IAuthenticatedUser user)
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

        /// <summary>
        /// Получить Grain со сведениями о защите проекта
        /// </summary>
        public IProjectProtectionGrain GetProtection()
        {
            if (grainFactory is null)
            {
                throw new InvalidOperationException("GrainFactory is null");
            }

            return grainFactory.GetGrain<IProjectProtectionGrain>(Id.Value);
        }
    }
}
