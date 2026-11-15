namespace TeamProject.App.DTO.Outgoing.Timeline
{
    public record TimelineDateDTO(DateOnly Date, IEnumerable<TimelineDateEventDTO> Events);
}
