using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Domain.ValueObjects.Student;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.App.Repositories
{
    public interface IGradeS2SRepository
    {
        public Task<IEnumerable<EstimationFromStudentToStudent>> GetByIterationIdAsync(IEnumerable<IterationId> iterationIds, CancellationToken cancellationToken);

        public Task<EstimationFromStudentToStudent?> GetByIdAsync(UserGuid fromUserId, IterationId iterationId, StudentId studentId, CancellationToken cancellationToken);

        public Task CreateAsync(EstimationFromStudentToStudent entity, CancellationToken cancellationToken);

        public Task UpdateAsync(EstimationFromStudentToStudent entity, CancellationToken cancellationToken);
    }
}
