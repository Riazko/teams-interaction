using TeamProject.Domain.ValueObjects.Meeting;
using TeamProject.Shared;

namespace TeamProject.Domain.Events
{
    public record MeetingDeleted(MeetingId Id) : IDomainEvent;
}
