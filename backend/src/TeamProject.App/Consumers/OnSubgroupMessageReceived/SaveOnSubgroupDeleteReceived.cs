using Microsoft.EntityFrameworkCore;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.Domain.Events;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Consumers.OnSubgroupMessageReceived
{
    public class SaveOnSubgroupDeleteReceived(TeamProjectDbContext dbContext) : IEventHandler<SubgroupDeleteReceived>
    {
        public async Task HandleAsync(SubgroupDeleteReceived message, CancellationToken cancellationToken)
        {
            var subgroup = await dbContext.Subgroups
                    .Where(x => x.Id == message.SubgroupId)
                    .SingleOrDefaultAsync(cancellationToken);

            if (subgroup is not null)
            {
                var projectInstance = await dbContext.GetProjectInstanceByIdAsync(subgroup.InstanceId, cancellationToken);

                if (projectInstance is null)
                {
                    return;
                }

                if (!projectInstance.StudentsLocked)
                {
                    dbContext.Subgroups.Remove(subgroup);

                    var participants = await dbContext.Participants
                        .Where(x => x.SubgroupId == message.SubgroupId)
                        .ToListAsync(cancellationToken);

                    foreach (var participant in participants)
                    {
                        dbContext.Participants.Remove(participant);
                    }

                    await dbContext.SaveChangesAsync(cancellationToken);
                }
            }
        }
    }
}
