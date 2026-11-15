using Microsoft.EntityFrameworkCore;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.App.Repositories;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Domain.ValueObjects.Student;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.App.Infrastructure.DB.Repositories
{
    public class GradeS2SRepository(TeamProjectDbContext dbContext) : IGradeS2SRepository
    {
        public async Task<IEnumerable<EstimationFromStudentToStudent>> GetByIterationIdAsync(IEnumerable<IterationId> iterationIds, CancellationToken cancellationToken)
        {
            var entities = await dbContext.EstimationsFromStudentToStudent
                .AsNoTracking()
                .Where(x => iterationIds.Contains(x.IterationId))
                .ToArrayAsync(cancellationToken);

            return entities;
        }

        public async Task<EstimationFromStudentToStudent?> GetByIdAsync(UserGuid fromUserId, IterationId iterationId, StudentId studentId, CancellationToken cancellationToken)
        {
            var entity = await dbContext.EstimationsFromStudentToStudent
                .AsNoTracking()
                .Where(x => x.CreatorId == fromUserId)
                .Where(x => x.IterationId == iterationId)
                .Where(x => x.StudentId == studentId)
                .SingleOrDefaultAsync(cancellationToken);

            return entity;
        }

        public async Task CreateAsync(EstimationFromStudentToStudent entity, CancellationToken cancellationToken)
        {
            dbContext.EstimationsFromStudentToStudent.Add(entity);

            await dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateAsync(EstimationFromStudentToStudent entity, CancellationToken cancellationToken)
        {
            dbContext.Entry(entity).State = EntityState.Modified;

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
