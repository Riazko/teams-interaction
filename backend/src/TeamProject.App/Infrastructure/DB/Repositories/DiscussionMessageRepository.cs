using Microsoft.EntityFrameworkCore;
using TeamProject.App.Infrastructure.DB.Constants;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.App.Repositories;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.ProjectInstance;

namespace TeamProject.App.Infrastructure.DB.Repositories
{
    public class DiscussionMessageRepository(TeamProjectDbContext dbContext) : IDiscussionMessageRepository
    {
        public async Task<IEnumerable<DiscussionMessage>> GetByInstanceId(InstanceId instanceId, CancellationToken cancellationToken)
        {
            var entities = await dbContext.DiscussionMessages
                .AsNoTracking()
                .Where(x => x.InstanceId == instanceId)
                .ToArrayAsync(cancellationToken);

            return entities;
        }

        public async Task<DiscussionMessage?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            var entity = await dbContext.DiscussionMessages
                .AsNoTracking()
                .Where(x => x.Id == id)
                .SingleOrDefaultAsync(cancellationToken);

            return entity;
        }

        public async Task AddAsync(DiscussionMessage entity, CancellationToken cancellationToken)
        {
            dbContext.DiscussionMessages.Add(entity);

            await dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task RemoveAsync(DiscussionMessage entity, CancellationToken cancellationToken)
        {
            dbContext.Entry(entity).Property(HiddenEntityField.IS_DELETED).CurrentValue = true;

            dbContext.Entry(entity).State = EntityState.Modified;

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
