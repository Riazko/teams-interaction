using TeamProject.Domain.Events;
using TeamProject.Integrations.ServiceBus.Contract;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Consumers.ParticipantEvents
{
    public class SentToServiceBusOnCompetencyBasedRoleCreated(IServiceBusClient serviceBusClient) : IEventHandler<CompetencyBasedRoleCreated>
    {
        public async Task HandleAsync(CompetencyBasedRoleCreated message, CancellationToken cancellationToken = default)
        {
            await serviceBusClient.SendOnCompetencyBasedRoleCreatedAsync(message.ThematicGroupId, message.Role, cancellationToken);
        }
    }
}
