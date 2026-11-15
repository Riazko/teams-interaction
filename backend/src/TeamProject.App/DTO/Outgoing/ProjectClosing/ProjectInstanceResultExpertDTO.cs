namespace TeamProject.App.DTO.Outgoing.ProjectClosing
{
    public class ProjectInstanceResultExpertDTO
    {
        /// <summary>
        /// Название компании
        /// </summary>
        public string? OrganizationName { get; set; } = null!;

        /// <summary>
        /// Ссылка на логотип организации
        /// </summary>
        public string? OrganizationLogoUrl { get; set; }

        /// <summary>
        /// ФИО
        /// </summary>
        public string PersonName { get; set; } = null!;

        /// <summary>
        /// Должность
        /// </summary>
        public string? JobPosition { get; set; }

        /// <summary>
        /// Отзыв о команде проекта
        /// </summary>
        public string? Feedback { get; set; }
    }
}
