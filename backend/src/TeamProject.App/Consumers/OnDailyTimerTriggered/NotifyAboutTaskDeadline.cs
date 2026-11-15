using TeamProject.App.Services.NotifingServices;
using TeamProject.Domain.Events;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Consumers.OnDailyTimerTriggered
{
    public class NotifyAboutTaskDeadline(ILogger<NotifyAboutTaskDeadline> logger, NotifyAboutTaskDeadlineService service) : IEventHandler<DailyTimerTriggeredEvent>
    {
        public async Task HandleAsync(DailyTimerTriggeredEvent message, CancellationToken cancellationToken)
        {
            logger.LogInformation("Run a search for uncompleted tasks");

            await service.NotifyAboutTaskDeadlineAsync(cancellationToken);
        }
    }
}
