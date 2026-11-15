using TeamProject.App.Services.UpdateServices;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Domain.Events;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Consumers.OnExpertInvited
{
    public class SynchronizeExpertsOnExpertInvited(ICoreDbContext dbContext, SynchronizeExpertsService service) : IEventHandler<ExpertInvited>
    {
        public async Task HandleAsync(ExpertInvited eventData, CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(eventData.InstanceId, cancellationToken);

            if (projectInstance is null)
            {
                return;
            }

            await service.SynchronizeExpertsAsync(projectInstance.Project.Id, cancellationToken);
        }
    }
}
