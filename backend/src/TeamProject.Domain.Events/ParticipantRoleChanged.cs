using TeamProject.Domain.ValueObjects.Participant;
using TeamProject.Shared;

namespace TeamProject.Domain.Events
{
    /// <summary>
    /// Событие при смене роли студента в проекте
    /// </summary>
    public record ParticipantRoleChanged(ParticipantId ParticipantId, string? OldRole, string? NewRole) : IDomainEvent;
}
