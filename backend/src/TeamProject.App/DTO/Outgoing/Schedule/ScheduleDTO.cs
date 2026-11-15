namespace TeamProject.App.DTO.Outgoing.Schedule
{
    public record ScheduleDTO(IEnumerable<ScheduleCuratorDTO> Curators, IEnumerable<ScheduleStudentDTO> Students);
}
