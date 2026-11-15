using Microsoft.EntityFrameworkCore;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.Domain.Events;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Consumers.ParticipantEvents
{
    public class UpdateCatalogOnParticipantRoleChanged(TeamProjectDbContext dbContext, IEventBus eventBus) : IEventHandler<ParticipantRoleChanged>
    {
        public async Task HandleAsync(ParticipantRoleChanged message, CancellationToken cancellationToken)
        {
            var instanceId = await dbContext.Participants
                .AsNoTracking()
                .Where(x => x.Id == message.ParticipantId)
                .Select(x => x.InstanceId)
                .SingleOrDefaultAsync(cancellationToken);

            if (instanceId is not null)
            {
                await eventBus.PublishAsync(new WorkspaceIndexUpdateRequested(instanceId), cancellationToken);
            }
        }
    }
}
