using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Task;

namespace TeamProject.App.Repositories
{
    public interface ITaskCommentRepository
    {
        public Task<IEnumerable<TaskCommentEntity>> GetByTaskIdAsync(TaskId taskId, CancellationToken cancellationToken);

        public Task<TaskCommentEntity?> GetByIdAsync(int id, CancellationToken cancellationToken);

        public Task CreateAsync(TaskCommentEntity entity, CancellationToken cancellationToken);
    }
}
