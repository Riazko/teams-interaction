using TeamProject.App.Services.UpdateServices;
using TeamProject.Domain.Events;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Consumers.OnWorkspaceIndexUpdateRequested
{
    public class UpdateWorkspaceIndex(UpdateCatalogueItemService service) : IEventHandler<WorkspaceIndexUpdateRequested>
    {
        public async Task HandleAsync(WorkspaceIndexUpdateRequested message, CancellationToken cancellationToken)
        {
            await service.UpdateWorkspaceIndexAsync(message.InstanceId, cancellationToken);
        }
    }
}
