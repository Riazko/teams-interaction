using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Shared;

namespace TeamProject.Domain.Events
{
    /// <summary>
    /// Запрошено обновление индекса в Elastic для заданного экземпляра проекта
    /// </summary>
    public record WorkspaceIndexUpdateRequested(InstanceId InstanceId) : IDomainEvent;
}
