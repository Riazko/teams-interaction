using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Shared;

namespace TeamProject.Projects.Contract.Events
{
    public record ProjectExpertDeleted(ProjectId ProjectId, UserGuid PersonId) : IDomainEvent;
}
