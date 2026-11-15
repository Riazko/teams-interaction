using TeamProject.Catalog.Contract;
using TeamProject.Domain.Events;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Consumers.ProjectInstanceEvents
{
    public class UpdateCatalogOnProjectInstanceCompleted(ICatalogModule catalogModule) : IEventHandler<ProjectInstanceCompleted>
    {
        public async Task HandleAsync(ProjectInstanceCompleted message, CancellationToken cancellationToken)
        {
            await catalogModule.UpdateIsActiveAsync(message.InstanceId, false, cancellationToken);
        }
    }
}
