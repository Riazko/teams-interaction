using TeamProject.Domain.Events;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Consumers.ProjectInstanceEvents
{
    public class UpdateShowcaseOnProjectInstanceCompleted(IEventBus eventBus) : IEventHandler<ProjectInstanceCompleted>
    {
        public async Task HandleAsync(ProjectInstanceCompleted message, CancellationToken cancellationToken)
        {
            await eventBus.PublishAsync(new ShowcaseSiteUpdateRequested(message.InstanceId), cancellationToken);
        }
    }
}
