using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Shared.EventBus;

namespace TeamProject.Domain.Events
{
    /// <summary>
    /// Сменился статус команды проекта
    /// </summary>
    /// <param name="ProjectId">Идентификатор проекта</param>
    /// <param name="HasStudents">Признак наличия/отсутствия студентов</param>
    public record ProjectTeamsStatusChanged(ProjectId ProjectId, bool HasStudents) : IEvent;
}
