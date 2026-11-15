using TeamProject.Domain.ValueObjects.Student;

namespace TeamProject.App.DTO.Outgoing.Schedule
{
    public record ScheduleStudentDTO(StudentId Id, string Fullname, IEnumerable<ScheduleEventDTO> Events);
}
