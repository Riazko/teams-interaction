using Microsoft.EntityFrameworkCore;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.App.Repositories;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Domain.ValueObjects.Student;

namespace TeamProject.App.Infrastructure.DB.Repositories
{
    public class GradeC2SRepository(TeamProjectDbContext dbContext) : IGradeC2SRepository
    {
        public async Task<IEnumerable<EstimationFromCuratorToStudent>> GetByIterationIdAsync(IEnumerable<IterationId> iterationIds, CancellationToken cancellationToken)
        {
            var entities = await dbContext.EstimationsFromCuratorToStudent
                .AsNoTracking()
                .Where(x => iterationIds.Contains(x.IterationId))
                .ToArrayAsync(cancellationToken);

            return entities;
        }

        public async Task<EstimationFromCuratorToStudent?> GetByIdAsync(IterationId iterationId, StudentId studentId, CancellationToken cancellationToken)
        {
            var entity = await dbContext.EstimationsFromCuratorToStudent
                .AsNoTracking()
                .Where(x => x.IterationId == iterationId)
                .Where(x => x.StudentId == studentId)
                .SingleOrDefaultAsync(cancellationToken);

            return entity;
        }

        public async Task CreateAsync(EstimationFromCuratorToStudent entity, CancellationToken cancellationToken)
        {
            dbContext.EstimationsFromCuratorToStudent.Add(entity);

            await dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateAsync(EstimationFromCuratorToStudent entity, CancellationToken cancellationToken)
        {
            dbContext.Entry(entity).State = EntityState.Modified;

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
