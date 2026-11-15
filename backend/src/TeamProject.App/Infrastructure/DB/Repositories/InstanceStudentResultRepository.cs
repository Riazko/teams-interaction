using Microsoft.EntityFrameworkCore;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.App.Repositories;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Student;

namespace TeamProject.App.Infrastructure.DB.Repositories
{
    public class InstanceStudentResultRepository : IInstanceStudentResultRepository
    {
        private readonly TeamProjectDbContext dbContext;

        public InstanceStudentResultRepository(TeamProjectDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<InstanceStudentResult>> GetByInstanceIdAsync(InstanceId instanceId, CancellationToken cancellationToken)
        {
            var entities = await dbContext.InstanceStudentResults
                .AsNoTracking()
                .Where(x => x.InstanceId == instanceId)
                .ToArrayAsync(cancellationToken);

            return entities;
        }

        public async Task<InstanceStudentResult?> GetByIdAsync(InstanceId instanceId, StudentId studentId, CancellationToken cancellationToken)
        {
            var entity = await dbContext.InstanceStudentResults
                .AsNoTracking()
                .Where(x => x.InstanceId == instanceId)
                .Where(x => x.StudentId == studentId)
                .SingleOrDefaultAsync(cancellationToken);

            return entity;
        }

        public async Task CreateAsync(InstanceStudentResult entity, CancellationToken cancellationToken)
        {
            dbContext.InstanceStudentResults.Add(entity);

            await dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateAsync(InstanceStudentResult entity, CancellationToken cancellationToken)
        {
            dbContext.Entry(entity).State = EntityState.Modified;

            await dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(InstanceStudentResult entity, CancellationToken cancellationToken)
        {
            dbContext.InstanceStudentResults.Remove(entity);

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
