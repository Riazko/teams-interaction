using TeamProject.Shared;

namespace TeamProject.Domain.Events
{
    public class ProjectInstanceResultChanged(Guid instanceId) : IDomainEvent
    {
        public Guid InstanceId { get; } = instanceId;

        public DateTime TimeStamp { get; } = DateTime.UtcNow;
    }
}
