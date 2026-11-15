using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Shared;

namespace TeamProject.Projects.Contract.Events
{
    public record ProjectThematicGroupDeleted(ProjectId ProjectId, ThematicGroupId ThematicGroupId) : IDomainEvent;
}
