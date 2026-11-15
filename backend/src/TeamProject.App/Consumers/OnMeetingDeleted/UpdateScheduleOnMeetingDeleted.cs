using TeamProject.Domain.Events;
using TeamProject.Integrations.Schedule.Contract;
using TeamProject.Integrations.Schedule.Contract.Models;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Consumers.OnMeetingDeleted
{
    public class UpdateScheduleOnMeetingDeleted(IScheduleService scheduleService) : IEventHandler<MeetingDeleted>
    {
        public async Task HandleAsync(MeetingDeleted message, CancellationToken cancellationToken)
        {
            await scheduleService.PublishAsync(new DeleteScheduleEventRequest(message.Id.ToString()), cancellationToken);
        }
    }
}
