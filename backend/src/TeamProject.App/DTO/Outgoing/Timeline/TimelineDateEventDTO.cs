using TeamProject.App.DTO.Outgoing.Person;

namespace TeamProject.App.DTO.Outgoing.Timeline
{
    public record TimelineDateEventDTO(TimeOnly Time, TimelineEventType EventType, PersonDTO? Person, IEnumerable<object> Entities);
}
