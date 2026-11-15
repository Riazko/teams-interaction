using Microsoft.EntityFrameworkCore;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.Projects.Contract.Events;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Consumers.OnProjectChanged
{
    public class UpdateProjectInstanceOnThematicGroupCreated(TeamProjectDbContext dbContext) : IEventHandler<ProjectThematicGroupCreated>
    {
        public async Task HandleAsync(ProjectThematicGroupCreated eventData, CancellationToken cancellationToken)
        {
            var projectInstances = await dbContext.ProjectInstances
                .Where(x => x.ProjectId == eventData.ProjectId)
                .ToListAsync(cancellationToken);

            foreach (var projectInstance in projectInstances)
            {
                if (eventData.IsMain)
                {
                    projectInstance.SetMainThematicGroupId(eventData.ThematicGroupId);
                }
                else
                {
                    projectInstance.AddAdditionalThematicGroupId(eventData.ThematicGroupId);
                }
            }

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
