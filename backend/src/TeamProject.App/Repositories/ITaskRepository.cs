using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Domain.ValueObjects.Task;

namespace TeamProject.App.Repositories
{
    public interface ITaskRepository
    {
        public Task<IEnumerable<TaskEntity>> GetByIterationIdAsync(IterationId iterationId, CancellationToken cancellationToken);

        public Task<IEnumerable<TaskEntity>> GetByIterationIdAsync(IEnumerable<IterationId> iterationIds, CancellationToken cancellationToken);

        public Task<IEnumerable<TaskEntity>> GetByDeadlineDateAsync(DateOnly date, CancellationToken cancellationToken);

        public Task<TaskEntity?> GetByIdAsync(TaskId id, CancellationToken cancellationToken);

        public Task CreateAsync(TaskEntity entity, CancellationToken cancellationToken);

        public Task UpdateAsync(TaskEntity entity, CancellationToken cancellationToken);

        public Task DeleteAsync(TaskEntity entity, CancellationToken cancellationToken);

        /// <summary>
        /// Переместить задачу в столбце
        /// </summary>
        public Task MoveAsync(TaskEntity entity, int newPosition, CancellationToken cancellationToken);

        /// <summary>
        /// Переместить задачу в заданный столбец той же итерации
        /// </summary>
        public Task MoveAsync(TaskEntity entity, TaskState? newTaskState, int newPosition, CancellationToken cancellationToken);

        /// <summary>
        /// Переместить задачу в заданный столбец другой итерации
        /// </summary>
        public Task MoveAsync(TaskEntity entity, IterationId newIterationId, TaskState? newTaskState, CancellationToken cancellationToken);
    }
}
