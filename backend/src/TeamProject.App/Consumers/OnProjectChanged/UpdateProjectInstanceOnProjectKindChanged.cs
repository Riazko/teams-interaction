using Microsoft.EntityFrameworkCore;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.Projects.Contract.Events;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Consumers.OnProjectChanged
{
    public class UpdateProjectInstanceOnProjectKindChanged(TeamProjectDbContext dbContext) : IEventHandler<ProjectKindChanged>
    {
        public async Task HandleAsync(ProjectKindChanged message, CancellationToken cancellationToken)
        {
            var entities = await dbContext.ProjectInstances
                .Where(x => x.ProjectId == message.ProjectId)
                .ToArrayAsync(cancellationToken);

            foreach (var entity in entities)
            {
                entity.SetProjectKind(message.ProjectKind);
            }

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
