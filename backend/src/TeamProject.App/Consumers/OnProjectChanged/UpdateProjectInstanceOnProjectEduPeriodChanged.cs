using Microsoft.EntityFrameworkCore;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.Projects.Contract.Events;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Consumers.OnProjectChanged
{
    public class UpdateProjectInstanceOnProjectEduPeriodChanged(TeamProjectDbContext dbContext) : IEventHandler<ProjectEduPeriodChanged>
    {
        public async Task HandleAsync(ProjectEduPeriodChanged message, CancellationToken cancellationToken)
        {
            var entities = await dbContext.ProjectInstances
                .Where(x => x.ProjectId == message.ProjectId)
                .ToArrayAsync(cancellationToken);

            foreach (var entity in entities)
            {
                entity.SetEduPeriod(message.EduPeriod);
            }

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
