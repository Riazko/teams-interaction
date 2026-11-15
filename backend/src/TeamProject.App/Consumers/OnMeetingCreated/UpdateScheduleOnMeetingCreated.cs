using TeamProject.App.Services;
using TeamProject.Domain.Events;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Consumers.OnMeetingCreated
{
    public class UpdateScheduleOnMeetingCreated(PublishMeetingService service, ILogger<UpdateScheduleOnMeetingCreated> logger) : IEventHandler<MeetingCreated>
    {
        public async Task HandleAsync(MeetingCreated message, CancellationToken cancellationToken)
        {
            logger.LogInformation("New event received: \"The meeting {meetingId} was created\"", message.Id);

            await service.PublishMeetingAsync(message.Id, true, cancellationToken);
        }
    }
}
