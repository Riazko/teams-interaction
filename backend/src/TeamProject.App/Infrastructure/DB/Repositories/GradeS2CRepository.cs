using Microsoft.EntityFrameworkCore;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.App.Repositories;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.App.Infrastructure.DB.Repositories
{
    public class GradeS2CRepository(TeamProjectDbContext dbContext) : IGradeS2CRepository
    {
        public async Task<IEnumerable<EstimationFromStudentToCurator>> GetByIterationIdAsync(IEnumerable<IterationId> iterationIds, CancellationToken cancellationToken)
        {
            var entities = await dbContext.EstimationsFromStudentToCurator
                .AsNoTracking()
                .Where(x => iterationIds.Contains(x.IterationId))
                .ToArrayAsync(cancellationToken);

            return entities;
        }

        public async Task<EstimationFromStudentToCurator?> GetByIdAsync(UserGuid fromUserId, IterationId iterationId, CancellationToken cancellationToken)
        {
            var entity = await dbContext.EstimationsFromStudentToCurator
                .AsNoTracking()
                .Where(x => x.CreatorId == fromUserId)
                .Where(x => x.IterationId == iterationId)
                .SingleOrDefaultAsync(cancellationToken);

            return entity;
        }

        public async Task CreateAsync(EstimationFromStudentToCurator entity, CancellationToken cancellationToken)
        {
            dbContext.EstimationsFromStudentToCurator.Add(entity);

            await dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateAsync(EstimationFromStudentToCurator entity, CancellationToken cancellationToken)
        {
            dbContext.Entry(entity).State = EntityState.Modified;

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
