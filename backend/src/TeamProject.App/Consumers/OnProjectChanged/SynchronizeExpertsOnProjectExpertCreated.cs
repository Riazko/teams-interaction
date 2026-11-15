using TeamProject.App.Services.UpdateServices;
using TeamProject.Projects.Contract.Events;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Consumers.OnProjectChanged
{
    public class SynchronizeExpertsOnProjectExpertCreated(SynchronizeExpertsService service) : IEventHandler<ProjectExpertCreated>
    {
        public async Task HandleAsync(ProjectExpertCreated message, CancellationToken cancellationToken)
        {
            await service.SynchronizeExpertsAsync(message.ProjectId, cancellationToken);
        }
    }
}
