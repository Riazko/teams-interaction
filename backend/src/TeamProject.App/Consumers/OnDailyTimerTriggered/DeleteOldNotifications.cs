using TeamProject.App.Repositories;
using TeamProject.Domain.Events;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Consumers.OnDailyTimerTriggered
{
    public class DeleteOldNotifications(INotificationRepository notificationRepository) : IEventHandler<DailyTimerTriggeredEvent>
    {
        public async Task HandleAsync(DailyTimerTriggeredEvent message, CancellationToken cancellationToken)
        {
            var refDate = DateOnly.FromDateTime(DateTime.Now).AddDays(-2);

            await notificationRepository.DeleteOlderThanAsync(refDate, cancellationToken);
        }
    }
}
