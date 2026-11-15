using TeamProject.Domain.Events;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Consumers.OnIterationDeleted
{
    public class UpdateIndexOnIterationDeleted(ILogger<UpdateIndexOnIterationDeleted> logger, IEventBus eventBus) : IEventHandler<IterationDeleted>
    {
        public async Task HandleAsync(IterationDeleted message, CancellationToken cancellationToken)
        {
            logger.LogInformation("New event received: \"The iteration {iterationId} was deleted\"", message.Id);

            await eventBus.PublishAsync(new WorkspaceIndexUpdateRequested(message.InstanceId), cancellationToken);
        }
    }
}
