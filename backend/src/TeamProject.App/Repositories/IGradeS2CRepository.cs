using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.App.Repositories
{
    public interface IGradeS2CRepository
    {
        public Task<IEnumerable<EstimationFromStudentToCurator>> GetByIterationIdAsync(IEnumerable<IterationId> iterationIds, CancellationToken cancellationToken);

        public Task<EstimationFromStudentToCurator?> GetByIdAsync(UserGuid fromUserId, IterationId iterationId, CancellationToken cancellationToken);

        public Task CreateAsync(EstimationFromStudentToCurator entity, CancellationToken cancellationToken);

        public Task UpdateAsync(EstimationFromStudentToCurator entity, CancellationToken cancellationToken);
    }
}
