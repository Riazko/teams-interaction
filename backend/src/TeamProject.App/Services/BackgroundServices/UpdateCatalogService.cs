using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.Domain.Events;
using TeamProject.Presentation.Scheduler.Services;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Services.BackgroundServices
{
    public class UpdateCatalogService(
        TeamProjectDbContext dbContext,
        IEventBus eventBus) : IUpdateCatalogService
    {
        public async Task Execute(CancellationToken cancellationToken = default)
        {
            var instanceIds = await dbContext.GetAllProjectInstanceIds(cancellationToken);

            var tasks = instanceIds.Select(instanceId => eventBus.PublishAsync(new WorkspaceIndexUpdateRequested(instanceId), cancellationToken));

            await Task.WhenAll(tasks);
        }
    }
}
