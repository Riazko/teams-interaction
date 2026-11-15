using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.App.DTO.Outgoing.Schedule
{
    public record ScheduleCuratorDTO(TeacherKey Id, string Fullname, IEnumerable<ScheduleEventDTO> Events);
}
