using TeamProject.App.Services.UpdateServices;
using TeamProject.Domain.Events;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Consumers.OnProjectInstanceCreated
{
    public class SynchronizeExpertsOnProjectInstanceCreated(SynchronizeExpertsService service) : IEventHandler<ProjectInstanceCreated>
    {
        public async Task HandleAsync(ProjectInstanceCreated message, CancellationToken cancellationToken)
        {
            await service.SynchronizeExpertsAsync(message.ProjectId, cancellationToken);
        }
    }
}
