using TeamProject.Domain.ValueObjects.EduProgram;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Shared;

namespace TeamProject.Projects.Contract.Events
{
    public record ProjectThematicGroupCreated(ProjectId ProjectId, ThematicGroupId ThematicGroupId, ProgramId ProgramId, bool IsMain) : IDomainEvent;
}
