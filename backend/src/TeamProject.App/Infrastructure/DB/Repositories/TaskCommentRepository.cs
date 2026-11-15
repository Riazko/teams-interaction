using Microsoft.EntityFrameworkCore;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.App.Repositories;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Task;

namespace TeamProject.App.Infrastructure.DB.Repositories
{
    public class TaskCommentRepository : ITaskCommentRepository
    {
        private readonly TeamProjectDbContext dbContext;

        public TaskCommentRepository(TeamProjectDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<TaskCommentEntity>> GetByTaskIdAsync(TaskId taskId, CancellationToken cancellationToken)
        {
            var entities = await dbContext.TaskComments
                .AsNoTracking()
                .Where(x => x.TaskId == taskId)
                .ToArrayAsync(cancellationToken);

            return entities;
        }

        public async Task<TaskCommentEntity?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            var entity = await dbContext.TaskComments
                .AsNoTracking()
                .Where(x => x.Id == id)
                .SingleOrDefaultAsync(cancellationToken);

            return entity;
        }

        public async Task CreateAsync(TaskCommentEntity entity, CancellationToken cancellationToken)
        {
            dbContext.TaskComments.Add(entity);

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
