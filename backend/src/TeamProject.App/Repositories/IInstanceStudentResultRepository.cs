using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Student;

namespace TeamProject.App.Repositories
{
    public interface IInstanceStudentResultRepository
    {
        public Task<IEnumerable<InstanceStudentResult>> GetByInstanceIdAsync(InstanceId instanceId, CancellationToken cancellationToken);

        public Task<InstanceStudentResult?> GetByIdAsync(InstanceId instanceId, StudentId studentId, CancellationToken cancellationToken);

        public Task CreateAsync(InstanceStudentResult entity, CancellationToken cancellationToken);

        public Task UpdateAsync(InstanceStudentResult entity, CancellationToken cancellationToken);

        public Task DeleteAsync(InstanceStudentResult entity, CancellationToken cancellationToken);
    }
}
