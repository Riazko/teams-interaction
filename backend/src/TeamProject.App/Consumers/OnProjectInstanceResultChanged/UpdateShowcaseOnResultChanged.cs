using TeamProject.Domain.Events;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Consumers.OnProjectInstanceResultChanged
{
    public class UpdateShowcaseOnResultChanged(IEventBus eventBus) : IEventHandler<ProjectInstanceResultChanged>
    {
        public async Task HandleAsync(ProjectInstanceResultChanged message, CancellationToken cancellationToken)
        {
            await eventBus.PublishAsync(new ShowcaseSiteUpdateRequested(new InstanceId(message.InstanceId)), cancellationToken);
        }
    }
}
