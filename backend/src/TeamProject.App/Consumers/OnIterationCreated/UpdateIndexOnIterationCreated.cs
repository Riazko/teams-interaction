using TeamProject.Domain.Events;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Consumers.OnIterationCreated
{
    /// <summary>
    /// Обновляет индекс для рабочего пространства при создании новой итерации
    /// </summary>
    public class UpdateIndexOnIterationCreated(ILogger<UpdateIndexOnIterationCreated> logger, IEventBus eventBus) : IEventHandler<IterationCreated>
    {
        public async Task HandleAsync(IterationCreated message, CancellationToken cancellationToken)
        {
            logger.LogInformation("New event received: \"The iteration {iterationId} was created\"", message.Id);

            await eventBus.PublishAsync(new WorkspaceIndexUpdateRequested(message.InstanceId), cancellationToken);
        }
    }
}
