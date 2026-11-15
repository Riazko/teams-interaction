using TeamProject.Domain.ValueObjects.EduProgram;
using TeamProject.Domain.ValueObjects.Project;

namespace TeamProject.Projects.Domain.Entities
{
    public class ProjectThematicGroupEntity
    {
        private ProjectThematicGroupEntity() { }

        internal ProjectThematicGroupEntity(ThematicGroupId id, ProjectId projectId, ProgramId programId, bool isMain, ProjectLevel level, ProjectCategory category, string shortTitle, string titleForDiploma)
        {
            Id = id;
            ProjectId = projectId;
            ProgramId = programId;
            IsMain = isMain;
            Level = level;
            Category = category;
            ShortTitle = shortTitle;
            TitleForDiploma = titleForDiploma;
            CreatedAt = DateTime.UtcNow;
        }

        public ThematicGroupId Id { get; private set; } = null!; // Not editable

        public ProjectId ProjectId { get; private set; } = null!; // Not editable

        public ProgramId ProgramId { get; private set; } = null!;

        internal void SetProgramId(ProgramId programId) => ProgramId = programId;

        /// <summary>
        /// Дата и время создания
        /// </summary>
        public DateTime CreatedAt { get; private set; }

        /// <summary>
        /// Дата и время последнего обновления
        /// </summary>
        public DateTime? UpdatedAt { get; private set; }

        /// <summary>
        /// Признак основной программы проекта
        /// </summary>
        public bool IsMain { get; private set; }

        internal void SetIsMain(bool isMain) => IsMain = isMain;

        /// <summary>
        /// Уровень сложности проекта
        /// </summary>
        public ProjectLevel Level { get; private set; } = null!;

        internal void SetProjectLevel(ProjectLevel level) => Level = level;

        /// <summary>
        /// Категория проекта (по виду работ)
        /// </summary>
        public ProjectCategory Category { get; private set; } = null!;

        internal void SetCategory(ProjectCategory category) => Category = category;

        /// <summary>
        /// Краткое название проекта (может отличаться от названия родительского проекта)
        /// </summary>
        public string ShortTitle { get; private set; } = null!;

        internal void SetShortTitle(string shortTitle) => ShortTitle = shortTitle;

        /// <summary>
        /// Название проекта для диплома (может отличаться от названия родительского проекта)
        /// </summary>
        public string TitleForDiploma { get; private set; } = null!;

        internal void SetTitleForDiploma(string titleForDiploma) => TitleForDiploma = titleForDiploma;

        /// <summary>
        /// Описание проекта
        /// </summary>
        public string? Description { get; private set; }

        public void SetDescription(string? description) => Description = description;

        /// <summary>
        /// Результаты проекта
        /// </summary>
        public string? Result { get; private set; }

        public void SetResult(string? result) => Result = result;

        /// <summary>
        /// Критерии оценивания
        /// </summary>
        public string? Criteria { get; private set; }

        public void SetCriteria(string? criteria) => Criteria = criteria;

        /// <summary>
        /// Эксперты
        /// </summary>
        public string? Experts { get; private set; }

        public void SetExperts(string? experts) => Experts = experts;

        /// <summary>
        /// Формируемые компетенции
        /// </summary>
        public string? Competences { get; private set; }

        public void SetCompetences(string? competences) => Competences = competences;

        /// <summary>
        /// Ресурсы
        /// </summary>
        private readonly List<ProjectResource> resources = [];

        /// <summary>
        /// Ресурсы
        /// </summary>
        public IReadOnlyCollection<ProjectResource> Resources => resources.AsReadOnly();

        public void SetResources(IEnumerable<ProjectResource> newResources)
        {
            resources.Clear();
            resources.AddRange(newResources);
        }

        /// <summary>
        /// Компетентностные роли
        /// </summary>
        private readonly List<string> competencyBasedRoles = [];

        /// <summary>
        /// Компетентностные роли
        /// </summary>
        public IReadOnlyCollection<string> CompetencyBasedRoles => competencyBasedRoles.AsReadOnly();

        public void SetCompetencyBasedRoles(IEnumerable<string> newRoles)
        {
            competencyBasedRoles.Clear();
            competencyBasedRoles.AddRange(newRoles);
        }
    }
}
