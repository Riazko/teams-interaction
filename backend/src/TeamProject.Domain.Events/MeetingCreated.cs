using TeamProject.Domain.ValueObjects.Meeting;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Shared;

namespace TeamProject.Domain.Events
{
    public record MeetingCreated(UserGuid InitiatorId, MeetingId Id, InstanceId InstanceId, string Title, DateOnly Date, TimeRange TimeRange, IEnumerable<UserGuid> ParticipantIds) : IDomainEvent
    {
        public string? Description { get; init; }

        public string? Location { get; init; }
    };
}
