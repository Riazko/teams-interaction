using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Shared;

namespace TeamProject.Domain.Events
{
    public record CompetencyBasedRoleCreated(ThematicGroupId ThematicGroupId, string Role) : IDomainEvent;
}
