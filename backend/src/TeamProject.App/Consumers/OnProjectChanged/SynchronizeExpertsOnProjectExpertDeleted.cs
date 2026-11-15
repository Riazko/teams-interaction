using TeamProject.App.Services.UpdateServices;
using TeamProject.Projects.Contract.Events;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Consumers.OnProjectChanged
{
    public class SynchronizeExpertsOnProjectExpertDeleted(SynchronizeExpertsService service) : IEventHandler<ProjectExpertDeleted>
    {
        public async Task HandleAsync(ProjectExpertDeleted message, CancellationToken cancellationToken)
        {
            await service.SynchronizeExpertsAsync(message.ProjectId, cancellationToken);
        }
    }
}
