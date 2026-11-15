using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Shared;

namespace TeamProject.Domain.Events
{
    public record ProtectionChanged(InstanceId InstanceId, UserGuid CreatorId, DateOnly Date, TimeRange TimeRange, bool Online, string Location, string? Comment) : IDomainEvent;
}
