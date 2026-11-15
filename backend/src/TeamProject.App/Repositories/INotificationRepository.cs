using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.App.Repositories
{
    public interface INotificationRepository
    {
        public Task<IEnumerable<Notification>> GetAllAsync(CancellationToken cancellationToken);

        public Task<IEnumerable<Notification>> GetByInstanceIdAsync(InstanceId instanceId, CancellationToken cancellationToken);

        public Task<IEnumerable<Notification>> GetByUserIdAsync(UserGuid userId, CancellationToken cancellationToken);

        public Task<Notification?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

        public Task AddAsync(Notification notification, CancellationToken cancellationToken);

        public Task UpdateAsync(Notification notification, CancellationToken cancellationToken);

        /// <summary>
        /// Удалить уведомления с датой создания старше указанной даты
        /// </summary>
        public Task DeleteOlderThanAsync(DateOnly date, CancellationToken cancellationToken);
    }
}
