using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Domain.ValueObjects.Task;

namespace TeamProject.App.Repositories
{
    public interface ITaskAttachmentRepository
    {
        public Task<IEnumerable<TaskAttachmentEntity>> GetByTaskIdAsync(TaskId taskId, CancellationToken cancellationToken);

        public Task<IEnumerable<TaskAttachmentEntity>> GetByIterationIdAsync(IterationId iterationId, CancellationToken cancellationToken);

        public Task<TaskAttachmentEntity?> GetByIdAsync(int id, CancellationToken cancellationToken);

        public Task CreateAsync(TaskAttachmentEntity entity, CancellationToken cancellationToken);

        public Task DeleteAsync(TaskAttachmentEntity entity, CancellationToken cancellationToken);
    }
}
