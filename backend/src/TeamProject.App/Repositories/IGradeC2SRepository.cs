using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Domain.ValueObjects.Student;

namespace TeamProject.App.Repositories
{
    public interface IGradeC2SRepository
    {
        public Task<IEnumerable<EstimationFromCuratorToStudent>> GetByIterationIdAsync(IEnumerable<IterationId> iterationIds, CancellationToken cancellationToken);

        public Task<EstimationFromCuratorToStudent?> GetByIdAsync(IterationId iterationId, StudentId studentId, CancellationToken cancellationToken);

        public Task CreateAsync(EstimationFromCuratorToStudent entity, CancellationToken cancellationToken);

        public Task UpdateAsync(EstimationFromCuratorToStudent entity, CancellationToken cancellationToken);
    }
}
