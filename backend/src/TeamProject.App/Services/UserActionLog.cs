using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.Entities;
using TeamProject.Core.Domain.Services;
using TeamProject.Domain.ValueObjects.ProjectInstance;

namespace TeamProject.App.Services
{
    internal class UserActionLog(TeamProjectDbContext dbContext) : IUserActionLog
    {
        public async Task AddAsync(IAuthenticatedUser user, InstanceId instanceId, string actionDescription, CancellationToken cancellationToken = default)
        {
            dbContext.UserActions.Add(new UserAction(user, instanceId, actionDescription));

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
