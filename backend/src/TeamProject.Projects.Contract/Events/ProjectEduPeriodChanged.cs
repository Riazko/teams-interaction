using TeamProject.Domain.ValueObjects.Period;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Shared;

namespace TeamProject.Projects.Contract.Events
{
    public record ProjectEduPeriodChanged(ProjectId ProjectId, EduPeriod EduPeriod) : IDomainEvent;
}
