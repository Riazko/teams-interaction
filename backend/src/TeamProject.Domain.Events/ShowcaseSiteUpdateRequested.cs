using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Shared.EventBus;

namespace TeamProject.Domain.Events
{
    /// <summary>
    /// Запрошено обновление визитки проекта на витрине проектов
    /// </summary>
    public record ShowcaseSiteUpdateRequested(InstanceId ProjectInstanceId) : IEvent;
}
