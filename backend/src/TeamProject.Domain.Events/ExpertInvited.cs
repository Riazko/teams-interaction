using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Shared;

namespace TeamProject.Domain.Events
{
    public record ExpertInvited(InstanceId InstanceId, UserGuid PersonId) : IDomainEvent;
}
