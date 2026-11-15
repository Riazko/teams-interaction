using TeamProject.App.Services.NotifingServices;
using TeamProject.Domain.Events;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Consumers.OnIterationCreated
{
    public class NotifyStudentsOnIterationCreated(ILogger<NotifyStudentsOnIterationCreated> logger, NotifyAboutNewIterationService service) : IEventHandler<IterationCreated>
    {
        public async Task HandleAsync(IterationCreated message, CancellationToken cancellationToken)
        {
            logger.LogInformation("New event received: \"The iteration {iterationId} was created\"", message.Id);

            await service.NotifyAboutNewIterationAsync(message.Id, cancellationToken);
        }
    }
}
