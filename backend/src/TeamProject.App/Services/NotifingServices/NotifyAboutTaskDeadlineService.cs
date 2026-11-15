using TeamProject.App.Repositories;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Notification;
using TeamProject.Domain.ValueObjects.Task;

namespace TeamProject.App.Services.NotifingServices
{
    public class NotifyAboutTaskDeadlineService(
        ICoreDbContext dbContext,
        ITaskRepository taskRepository,
        INotificationRepository notificationRepository,
        ILogger<NotifyAboutTaskDeadlineService> logger)
    {
        public async Task NotifyAboutTaskDeadlineAsync(CancellationToken cancellationToken)
        {
            var today = DateOnly.FromDateTime(DateTime.Now);

            var deadlineDate = today.AddDays(TaskEntity.DAYS_BEFORE_TASK_DEADLINE_NOTIFICATION);

            var tasks = await taskRepository.GetByDeadlineDateAsync(deadlineDate, cancellationToken);

            var incompleteTasks = tasks.Where(x => x.Status == TaskState.IN_PROGRESS);

            foreach (var task in incompleteTasks)
            {
                try
                {
                    var projectInstance = await dbContext.GetProjectInstanceByIterationIdAsync(task.IterationId, cancellationToken);

                    if (projectInstance is null) continue;

                    var iteration = projectInstance.GetIterationById(task.IterationId);

                    if (task.ExecutorParticipantId is null) continue;

                    var participant = projectInstance.GetParticipantById(task.ExecutorParticipantId);

                    var msg = $"Истекает срок выполнения задачи \"{task.Title}\". Крайний срок исполнения {task.Deadline:dd.MM.yyyy}";

                    var notification = new Notification(participant.UserGuid, iteration.InstanceId, NotificationType.NOTIFICATION_FOR_STUDENT_ABOUT_TASK_EXPIRATION_APPROACHING, msg);

                    await notificationRepository.AddAsync(notification, cancellationToken);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Failed to send notification");
                }
            }
        }
    }
}
