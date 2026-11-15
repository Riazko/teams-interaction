using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Shared;

namespace TeamProject.Projects.Contract.Events
{
    public record ProjectKindChanged(ProjectId ProjectId, ProjectKind ProjectKind) : IDomainEvent;
}
