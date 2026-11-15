using TeamProject.Domain.ValueObjects.Participant;
using TeamProject.Shared;

namespace TeamProject.Domain.Events
{
    /// <summary>
    /// Событие при назначении роли "Руководитель" одному из студентов, участвующих в проекте
    /// </summary>
    public record ParticipantBecameTeamLeader(ParticipantId ParticipantId) : IDomainEvent;
}
