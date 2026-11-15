using TeamProject.Domain.ValueObjects.Participant;
using TeamProject.Domain.ValueObjects.Task;
using TeamProject.Shared;

namespace TeamProject.Domain.Events
{
    public record TaskAssignedToStudentEvent(TaskId TaskId, ParticipantId ParticipantId) : IDomainEvent;
}
