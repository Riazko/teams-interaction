namespace TeamProject.Integrations.GitLab.Contract.Models
{
    public class GitLabGroup
    {
        /// <summary>
        /// Путь к группе (фигурирует в URL)
        /// </summary>
        public string Path { get; set; } = null!;

        /// <summary>
        /// Имя группы
        /// </summary>
        public string Name { get; set; } = null!;

        /// <summary>
        /// Описание
        /// </summary>
        public string? Description { get; set; }
    }
}
