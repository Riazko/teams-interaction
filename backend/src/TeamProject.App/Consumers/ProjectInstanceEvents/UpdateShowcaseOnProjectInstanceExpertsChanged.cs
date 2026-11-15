using TeamProject.Domain.Events;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Consumers.ProjectInstanceEvents
{
    public class UpdateShowcaseOnProjectInstanceExpertsChanged(IEventBus eventBus) : IEventHandler<ProjectInstanceExpertsChanged>
    {
        public async Task HandleAsync(ProjectInstanceExpertsChanged message, CancellationToken cancellationToken)
        {
            await eventBus.PublishAsync(new ShowcaseSiteUpdateRequested(message.ProjectInstanceId), cancellationToken);
        }
    }
}
