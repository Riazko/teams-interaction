using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.ProjectInstance;

namespace TeamProject.App.Repositories
{
    public interface IDiscussionMessageRepository
    {
        public Task<IEnumerable<DiscussionMessage>> GetByInstanceId(InstanceId instanceId, CancellationToken cancellationToken);

        public Task<DiscussionMessage?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

        public Task AddAsync(DiscussionMessage entity, CancellationToken cancellationToken);

        public Task RemoveAsync(DiscussionMessage entity, CancellationToken cancellationToken);
    }
}
