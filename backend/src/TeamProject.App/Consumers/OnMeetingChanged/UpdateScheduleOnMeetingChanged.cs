using TeamProject.App.Services;
using TeamProject.Domain.Events;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Consumers.OnMeetingChanged
{
    public class UpdateScheduleOnMeetingChanged(PublishMeetingService service, ILogger<UpdateScheduleOnMeetingChanged> logger) : IEventHandler<MeetingChanged>
    {
        public async Task HandleAsync(MeetingChanged message, CancellationToken cancellationToken)
        {
            logger.LogInformation("New event received: \"The meeting {meetingId} was changed\"", message.Id);

            await service.PublishMeetingAsync(message.Id, false, cancellationToken);
        }
    }
}
