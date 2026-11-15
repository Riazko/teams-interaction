using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Task;

namespace TeamProject.App.Repositories
{
    public interface ITaskStateChangeRepository
    {
        public Task<IEnumerable<TaskStateChangeEntity>> GetByTaskIdAsync(TaskId taskId, CancellationToken cancellationToken);

        public Task<TaskStateChangeEntity?> GetByIdAsync(int id, CancellationToken cancellationToken);

        public Task CreateAsync(TaskStateChangeEntity entity, CancellationToken cancellationToken);
    }
}
