using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Shared;

namespace TeamProject.Domain.Events
{
    /// <summary>
    /// Изменился состав экспертов экземпляра проекта
    /// </summary>
    public record ProjectInstanceExpertsChanged(InstanceId ProjectInstanceId) : IDomainEvent;
}
