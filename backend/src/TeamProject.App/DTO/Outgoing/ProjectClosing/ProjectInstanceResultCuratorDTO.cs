namespace TeamProject.App.DTO.Outgoing.ProjectClosing
{
    public class ProjectInstanceResultCuratorDTO
    {
        /// <summary>
        /// Название компании куратора
        /// </summary>
        public string OrganizationName { get; set; } = null!;

        /// <summary>
        /// Ссылка на логотип организации
        /// </summary>
        public string? OrganizationLogoUrl { get; set; }

        /// <summary>
        /// ФИО куратора
        /// </summary>
        public string PersonName { get; set; } = null!;

        /// <summary>
        /// Должность
        /// </summary>
        public string? JobPosition { get; set; }

        /// <summary>
        /// Отзыв
        /// </summary>
        public string? Feedback { get; set; }
    }
}
