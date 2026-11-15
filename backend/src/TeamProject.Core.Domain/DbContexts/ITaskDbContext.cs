using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.ProjectInstance;

namespace TeamProject.Core.Domain.DbContexts
{
    public interface ITaskDbContext
    {
        /// <summary>
        /// Получить задачи экземпляра проекта
        /// </summary>
        public Task<IEnumerable<TaskEntity>> GetProjectInstanceTasksAsync(InstanceId instanceId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Сохранить изменения
        /// </summary>
        public Task SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
