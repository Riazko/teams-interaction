namespace TeamProject.App.DTO.Outgoing.ProjectClosing
{
    public class ProjectInstanceResultCustomerDTO
    {
        /// <summary>
        /// Название компании заказчика
        /// </summary>
        public string OrganizationName { get; set; } = null!;

        /// <summary>
        /// Ссылка на логотип организации
        /// </summary>
        public string? OrganizationLogoUrl { get; set; }

        /// <summary>
        /// ФИО заказчика
        /// </summary>
        public string PersonName { get; set; } = null!;

        /// <summary>
        /// Должность
        /// </summary>
        public string? JobPosition { get; set; }

        /// <summary>
        /// Разрешение на публикацию
        /// </summary>
        public bool? Publish { get; set; }

        /// <summary>
        /// Комментарий к разрешению на публикацию
        /// </summary>
        public string? PublishComment { get; set; }

        /// <summary>
        /// Отзыв о команде проекта
        /// </summary>
        public string? Feedback { get; set; }
    }
}
