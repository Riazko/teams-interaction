using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Shared;

namespace TeamProject.Projects.Contract.Events
{
    public record ProjectPassportNumberChanged(ProjectId ProjectId, ProjectPassportNumber PassportNumber) : IDomainEvent;
}
