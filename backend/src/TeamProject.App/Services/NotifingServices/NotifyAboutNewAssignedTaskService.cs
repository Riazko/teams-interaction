using Microsoft.EntityFrameworkCore;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.App.Repositories;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Notification;
using TeamProject.Domain.ValueObjects.Task;

namespace TeamProject.App.Services.NotifingServices
{
    /// <summary>
    /// Создание уведомления для участника о том, что он был назначен исполнителем задачи
    /// </summary>
    public class NotifyAboutNewAssignedTaskService(
        TeamProjectDbContext dbContext,
        INotificationRepository notificationRepository)
    {
        public async Task NotifyAboutNewAssignedTaskAsync(TaskId taskId, CancellationToken cancellationToken)
        {
            var queryResult = await dbContext.Tasks
                .AsNoTracking()
                .Where(x => x.Id == taskId)
                .Join(dbContext.Participants, t => t.ExecutorParticipantId, p => p.Id, (t, p) => new
                {
                    t.Title,
                    t.Deadline,
                    p.UserGuid,
                    p.InstanceId,
                })
                .SingleOrDefaultAsync(cancellationToken);

            if (queryResult is null)
            {
                return;
            }

            var message = queryResult.Deadline.HasValue
                ? $"Вы назначены исполнителем задачи \"{queryResult.Title}\". Крайний срок исполнения {queryResult.Deadline.Value:dd.MM.yyyy}"
                : $"Вы назначены исполнителем задачи \"{queryResult.Title}\"";

            var notification = new Notification(queryResult.UserGuid, queryResult.InstanceId, NotificationType.NOTIFICATION_FOR_STUDENT_ABOUT_NEW_ASSIGNED_TASK, message);

            await notificationRepository.AddAsync(notification, cancellationToken);
        }
    }
}
