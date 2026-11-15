using TeamProject.Domain.ValueObjects.EduProgram;
using TeamProject.Domain.ValueObjects.Project;

namespace TeamProject.Core.Domain.Entities
{
    /// <summary>
    /// Особенности проекта для образовательной программы
    /// </summary>
    public class ThematicGroup
    {
        private ThematicGroup()
        {
            // EF constructor
        }

        public ThematicGroupId Id { get; private set; } = null!;

        public ProjectId ProjectId { get; private set; } = null!;

        public ProgramId ProgramId { get; private set; } = null!;

        public EduProgram Program { get; private set; } = null!;

        /// <summary>
        /// Признак основной программы проекта
        /// </summary>
        public bool IsMain { get; private set; }

        /// <summary>
        /// Уровень сложности проекта
        /// </summary>
        public ProjectLevel Level { get; private set; } = null!;

        /// <summary>
        /// Категория проекта (по виду работ)
        /// </summary>
        public ProjectCategory Category { get; private set; } = null!;

        /// <summary>
        /// Краткое название проекта (может отличаться от названия родительского проекта)
        /// </summary>
        public string ShortTitle { get; private set; } = null!;

        /// <summary>
        /// Название проекта для диплома (может отличаться от названия родительского проекта)
        /// </summary>
        public string TitleForDiploma { get; private set; } = null!;

        /// <summary>
        /// Описание проекта
        /// </summary>
        public string? Description { get; private set; }

        /// <summary>
        /// Результаты проекта
        /// </summary>
        public string? Result { get; private set; }

        /// <summary>
        /// Критерии оценивания
        /// </summary>
        public string? Criteria { get; private set; }

        /// <summary>
        /// Эксперты
        /// </summary>
        public string? Experts { get; private set; }

        /// <summary>
        /// Формируемые компетенции
        /// </summary>
        public string? Competences { get; private set; }

        /// <summary>
        /// Ресурсы
        /// </summary>
        private readonly List<ProjectResource> resources = [];

        /// <summary>
        /// Ресурсы
        /// </summary>
        public IEnumerable<ProjectResource> Resources => resources.AsEnumerable();

        /// <summary>
        /// Компетентностные роли
        /// </summary>
        public readonly List<string> competencyBasedRoles = [];

        /// <summary>
        /// Компетентностные роли
        /// </summary>
        public IEnumerable<string> CompetencyBasedRoles => competencyBasedRoles.AsEnumerable();
    }
}
