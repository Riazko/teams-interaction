using TeamProject.Core.Domain.DbContexts;
using TeamProject.Domain.Events;
using TeamProject.Projects.Contract.Events;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Consumers.OnProjectChanged
{
    public class UpdateCatalogOnProjectPassportNumberChanged(ICoreDbContext dbContext, IEventBus eventBus) : IEventHandler<ProjectPassportNumberChanged>
    {
        public async Task HandleAsync(ProjectPassportNumberChanged message, CancellationToken cancellationToken)
        {
            var instances = await dbContext.GetProjectInstancesByProjectIdAsync(message.ProjectId, cancellationToken);

            var events = instances.Select(x => new WorkspaceIndexUpdateRequested(x.Id));

            var tasks = events.Select(x => eventBus.PublishAsync(x, cancellationToken));

            await Task.WhenAll(tasks);
        }
    }
}
