using TeamProject.App.Services.NotifingServices;
using TeamProject.Domain.Events;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Consumers.ParticipantEvents
{
    public class NotifyOnParticipantBecameTeamLeader(ILogger<NotifyOnParticipantBecameTeamLeader> logger, NotifyAboutStudentBecameTeamLeaderService service) : IEventHandler<ParticipantBecameTeamLeader>
    {
        public async Task HandleAsync(ParticipantBecameTeamLeader message, CancellationToken cancellationToken)
        {
            var participantId = message.ParticipantId;

            logger.LogInformation("New event received: \"The participant [{participantId}] became a team leader\"", participantId);

            await service.NotifyAboutStudentBecameTeamLeaderAsync(participantId, cancellationToken);
        }
    }
}
