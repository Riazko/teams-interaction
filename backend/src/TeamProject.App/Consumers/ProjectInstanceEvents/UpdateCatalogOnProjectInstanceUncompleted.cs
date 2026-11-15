using TeamProject.Catalog.Contract;
using TeamProject.Domain.Events;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Consumers.ProjectInstanceEvents
{
    public class UpdateCatalogOnProjectInstanceUncompleted(ICatalogModule catalogModule) : IEventHandler<ProjectInstanceUncompleted>
    {
        public async Task HandleAsync(ProjectInstanceUncompleted message, CancellationToken cancellationToken)
        {
            await catalogModule.UpdateIsActiveAsync(message.InstanceId, true, cancellationToken);
        }
    }
}
