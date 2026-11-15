using TeamProject.App.Services.NotifingServices;
using TeamProject.Domain.Events;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Consumers.OnTaskAssignedToStudent
{
    public class NotifyOnTaskAssignedToStudent(ILogger<NotifyOnTaskAssignedToStudent> logger, NotifyAboutNewAssignedTaskService service) : IEventHandler<TaskAssignedToStudentEvent>
    {
        public async Task HandleAsync(TaskAssignedToStudentEvent message, CancellationToken cancellationToken)
        {
            var taskId = message.TaskId;
            var participantId = message.ParticipantId;

            logger.LogInformation("New event received: \"The task {taskId} was assigned to the participant {participantId}\"", taskId, participantId);

            await service.NotifyAboutNewAssignedTaskAsync(taskId, cancellationToken);
        }
    }
}
