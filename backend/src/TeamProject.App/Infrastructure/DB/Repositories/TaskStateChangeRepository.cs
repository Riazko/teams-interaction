using Microsoft.EntityFrameworkCore;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.App.Repositories;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Task;

namespace TeamProject.App.Infrastructure.DB.Repositories
{
    public class TaskStateChangeRepository : ITaskStateChangeRepository
    {
        private readonly TeamProjectDbContext dbContext;

        public TaskStateChangeRepository(TeamProjectDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<TaskStateChangeEntity>> GetByTaskIdAsync(TaskId taskId, CancellationToken cancellationToken)
        {
            var entities = await dbContext.TaskStateChanges
                .AsNoTracking()
                .Where(x => x.TaskId == taskId)
                .ToArrayAsync(cancellationToken);

            return entities;
        }

        public async Task<TaskStateChangeEntity?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            var entity = await dbContext.TaskStateChanges
                .AsNoTracking()
                .Where(x => x.Id == id)
                .SingleOrDefaultAsync(cancellationToken);

            return entity;
        }

        public async Task CreateAsync(TaskStateChangeEntity entity, CancellationToken cancellationToken)
        {
            dbContext.TaskStateChanges.Add(entity);

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
