using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Shared;

namespace TeamProject.Domain.Events
{
    public record IterationChanged(UserGuid InitiatorId, IterationId Id, InstanceId InstanceId, string Title, DateRange DateRange) : IDomainEvent;
}
