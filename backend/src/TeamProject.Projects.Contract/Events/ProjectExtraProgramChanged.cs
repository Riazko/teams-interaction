using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Shared;
using static TeamProject.Projects.Contract.Events.ProjectExtraProgramChanged;

namespace TeamProject.Projects.Contract.Events
{
    /// <summary>
    /// Изменилась образовательная программа дополнительной професиональной переподготовки проекта
    /// </summary>
    /// <param name="ProjectId">Идентификатор проекта</param>
    /// <param name="ExtraProgramId">Идентификатор ОП ДПП</param>
    public record ProjectExtraProgramChanged(ProjectId ProjectId, ExtraProgramDTO? ExtraProgram) : IDomainEvent
    {
        public record ExtraProgramDTO(int Id, string Code, string Name);
    }
}
