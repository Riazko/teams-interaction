using Microsoft.EntityFrameworkCore;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.App.Repositories;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Domain.ValueObjects.Task;

namespace TeamProject.App.Infrastructure.DB.Repositories
{
    public class TaskAttachmentRepository : ITaskAttachmentRepository
    {
        private readonly TeamProjectDbContext dbContext;

        public TaskAttachmentRepository(TeamProjectDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<TaskAttachmentEntity>> GetByTaskIdAsync(TaskId taskId, CancellationToken cancellationToken)
        {
            var entities = await dbContext.TaskAttachments
                .AsNoTracking()
                .Where(x => x.TaskId == taskId)
                .ToArrayAsync(cancellationToken);

            return entities;
        }

        public async Task<IEnumerable<TaskAttachmentEntity>> GetByIterationIdAsync(IterationId iterationId, CancellationToken cancellationToken)
        {
            var entities = await dbContext.TaskAttachments
                .AsNoTracking()
                .Join(dbContext.Tasks, a => a.TaskId, t => t.Id, (a, t) => new
                {
                    Task = t,
                    Attachment = a,
                })
                .Where(x => x.Task.IterationId == iterationId)
                .Select(x => x.Attachment)
                .ToArrayAsync(cancellationToken);

            return entities;
        }

        public async Task<TaskAttachmentEntity?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            var entity = await dbContext.TaskAttachments
                .AsNoTracking()
                .Where(x => x.Id == id)
                .SingleOrDefaultAsync(cancellationToken);

            return entity;
        }

        public async Task CreateAsync(TaskAttachmentEntity entity, CancellationToken cancellationToken)
        {
            dbContext.TaskAttachments.Add(entity);

            await dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(TaskAttachmentEntity entity, CancellationToken cancellationToken)
        {
            dbContext.TaskAttachments.Remove(entity);

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
