using TeamProject.Domain.Events;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Consumers.ProjectInstanceEvents
{
    public class UpdateCatalogOnProjectInstanceCreated(IEventBus eventBus) : IEventHandler<ProjectInstanceCreated>
    {
        public async Task HandleAsync(ProjectInstanceCreated message, CancellationToken cancellationToken = default)
        {
            await eventBus.PublishAsync(new WorkspaceIndexUpdateRequested(message.ProjectInstanceId), cancellationToken);
        }
    }
}
