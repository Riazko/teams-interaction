using TeamProject.App.Repositories;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Notification;
using TeamProject.Domain.ValueObjects.Participant;

namespace TeamProject.App.Services.NotifingServices
{
    /// <summary>
    /// Создание уведомления для участника о том, что он был назначен руководителем проекта
    /// </summary>
    public class NotifyAboutStudentBecameTeamLeaderService(
        ICoreDbContext dbContext,
        INotificationRepository notificationRepository)
    {
        public async Task NotifyAboutStudentBecameTeamLeaderAsync(ParticipantId participantId, CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByParticipantIdAsync(participantId, cancellationToken);

            if (projectInstance is null)
            {
                return;
            }

            var participant = projectInstance.GetParticipantById(participantId);

            var message = "Вы назначены руководителем проекта со стороны студенческой команды";

            var notification = new Notification(participant.UserGuid, participant.InstanceId, NotificationType.NOTIFICATION_FOR_STUDENT_WHO_BECOME_TEAMLEAD, message);

            await notificationRepository.AddAsync(notification, cancellationToken);
        }
    }
}
