using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Shared;

namespace TeamProject.Projects.Contract.Events
{
    public record ProjectTitleChanged(ProjectId ProjectId, string Title) : IDomainEvent;
}
