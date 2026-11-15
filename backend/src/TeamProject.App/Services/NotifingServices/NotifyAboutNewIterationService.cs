using TeamProject.App.Repositories;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Domain.ValueObjects.Notification;

namespace TeamProject.App.Services.NotifingServices
{
    /// <summary>
    /// Создание уведомления для участников о том, что была создана новая итерация
    /// </summary>
    public class NotifyAboutNewIterationService(
        ICoreDbContext dbContext,
        INotificationRepository notificationRepository)
    {
        public async Task NotifyAboutNewIterationAsync(IterationId iterationId, CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByIterationIdAsync(iterationId, cancellationToken);

            if (projectInstance is null)
            {
                return;
            }

            var iteration = projectInstance.Iterations.Single(x => x.Id == iterationId);

            var message = $"Создана новая итерация \"{iteration.Title}\"";

            foreach (var participant in projectInstance.GetParticipants())
            {
                var notification = new Notification(participant.UserGuid, projectInstance.Id, NotificationType.NOTIFICATION_FOR_STUDENT_THAT_NEW_ITERATION_WAS_CREATED, message);

                await notificationRepository.AddAsync(notification, cancellationToken);
            }
        }
    }
}
