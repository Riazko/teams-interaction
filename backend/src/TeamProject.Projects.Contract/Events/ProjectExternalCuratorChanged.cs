using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Shared;

namespace TeamProject.Projects.Contract.Events
{
    public record ProjectExternalCuratorChanged(ProjectId ProjectId, UserGuid? ExternalCuratorPersonGuid) : IDomainEvent;
}
