using TeamProject.Domain.ValueObjects.Period;
using TeamProject.Domain.ValueObjects.Project;

namespace TeamProject.Projects.Contract.Events
{
    public record ProjectCreated(ProjectId ProjectId, EduPeriod EduPeriod, string ProjectTitle, IEnumerable<ThematicGroupId> ThematicGroupIds);
}
