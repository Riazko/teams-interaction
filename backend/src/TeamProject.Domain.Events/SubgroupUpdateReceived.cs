using TeamProject.Domain.ValueObjects.Period;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Student;
using TeamProject.Domain.ValueObjects.Subgroup;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Shared.EventBus;
using static TeamProject.Domain.Events.SubgroupUpdateReceived;

namespace TeamProject.Domain.Events
{
    public record SubgroupUpdateReceived(SubgroupId Id, EduPeriod EduPeriod, ThematicGroupId ThematicGroupId, InstanceNumber InstanceNumber, TeacherKey? CuratorId, IEnumerable<StudentDTO> Students) : IEvent
    {
        public record StudentDTO(StudentId StudentId, StudentGroupId GroupId, string GroupName, string? RunpId);
    }
}
