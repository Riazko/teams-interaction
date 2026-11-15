using Microsoft.EntityFrameworkCore;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.App.Repositories;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.App.Infrastructure.DB.Repositories
{
    public class NotificationRepository(TeamProjectDbContext dbContext) : INotificationRepository
    {
        public async Task<IEnumerable<Notification>> GetAllAsync(CancellationToken cancellationToken)
        {
            var entities = await dbContext.Notifications
                .AsNoTracking()
                .Where(x => !x.SentAt.HasValue)
                .ToArrayAsync(cancellationToken);

            return entities;
        }

        public async Task<IEnumerable<Notification>> GetByInstanceIdAsync(InstanceId instanceId, CancellationToken cancellationToken)
        {
            var entities = await dbContext.Notifications
                .AsNoTracking()
                .Where(x => !x.SentAt.HasValue)
                .Where(x => x.WorkspaceId == instanceId)
                .ToArrayAsync(cancellationToken);

            return entities;
        }

        public async Task<IEnumerable<Notification>> GetByUserIdAsync(UserGuid userId, CancellationToken cancellationToken)
        {
            var entities = await dbContext.Notifications
                .AsNoTracking()
                .Where(x => !x.SentAt.HasValue)
                .Where(x => x.AdresseeId == userId)
                .ToArrayAsync(cancellationToken);

            return entities;
        }

        public async Task<Notification?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            var entity = await dbContext.Notifications
                .AsNoTracking()
                .Where(x => !x.SentAt.HasValue)
                .Where(x => x.Id == id)
                .SingleOrDefaultAsync(cancellationToken);

            return entity;
        }

        public async Task AddAsync(Notification notification, CancellationToken cancellationToken)
        {
            dbContext.Notifications.Add(notification);

            await dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateAsync(Notification notification, CancellationToken cancellationToken)
        {
            dbContext.Entry(notification).State = EntityState.Modified;

            await dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteOlderThanAsync(DateOnly date, CancellationToken cancellationToken)
        {
            var datetime = date.ToDateTime(new TimeOnly(0, 0, 0), DateTimeKind.Utc);

            await dbContext.Notifications
                .Where(x => x.CreatedAt < datetime)
                .ExecuteDeleteAsync(cancellationToken);
        }
    }
}
