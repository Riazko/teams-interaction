using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Shared;

namespace TeamProject.Domain.Events
{
    public record ProjectInstanceCompleted(UserGuid Initiator, InstanceId InstanceId, ProjectId ProjectId, InstanceNumber InstanceNumber, ProjectLevel Level, int? ExpertsScore) : IDomainEvent
    {
        public DateTime DateTime { get; } = DateTime.UtcNow;
    };
}
