using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Shared;

namespace TeamProject.Domain.Events
{
    /// <summary>
    /// Событие: создан экземпляр проекта
    /// </summary>
    /// <param name="ProjectInstanceId">Идентификатор экземпляра проекта</param>
    public record ProjectInstanceCreated(InstanceId ProjectInstanceId, ProjectId ProjectId, InstanceNumber InstanceNumber) : IDomainEvent;
}
