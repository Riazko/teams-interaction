using Microsoft.EntityFrameworkCore;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.Projects.Contract.Events;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Consumers.OnProjectChanged
{
    public class UpdateProjectInstanceOnThematicGroupDeleted(TeamProjectDbContext dbContext) : IEventHandler<ProjectThematicGroupDeleted>
    {
        public async Task HandleAsync(ProjectThematicGroupDeleted eventData, CancellationToken cancellationToken)
        {
            var projectInstances = await dbContext.ProjectInstances
                .Where(x => x.ProjectId == eventData.ProjectId)
                .ToListAsync(cancellationToken);

            foreach (var projectInstance in projectInstances)
            {
                if (projectInstance.MainThematicGroupId is not null && projectInstance.MainThematicGroupId == eventData.ThematicGroupId)
                {
                    throw new InvalidOperationException("Main thematic group cannot be deleted");
                }
                else
                {
                    projectInstance.RemoveAdditionalThematicGroupId(eventData.ThematicGroupId);
                }
            }

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
