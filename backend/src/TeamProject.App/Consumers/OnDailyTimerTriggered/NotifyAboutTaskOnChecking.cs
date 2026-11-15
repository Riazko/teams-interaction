using TeamProject.App.Services.NotifingServices;
using TeamProject.Domain.Events;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Consumers.OnDailyTimerTriggered
{
    public class NotifyAboutTaskOnChecking(ILogger<NotifyAboutTaskOnChecking> logger, NotifyAboutTaskOnCheckingService service) : IEventHandler<DailyTimerTriggeredEvent>
    {
        public async Task HandleAsync(DailyTimerTriggeredEvent message, CancellationToken cancellationToken)
        {
            logger.LogInformation("Run a search for tasks on checking");

            await service.NotifyAboutTaskOnCheckingAsync(cancellationToken);
        }
    }
}
