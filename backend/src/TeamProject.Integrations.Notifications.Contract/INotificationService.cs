namespace TeamProject.Integrations.Notifications.Contract
{
    public interface INotificationService
    {
        /// <summary>
        /// Отправить сообщение пользователю
        /// </summary>
        /// <param name="userAccountName">Идентификатор учетной записи пользователя</param>
        /// <param name="header">Заголовок сообщения</param>
        /// <param name="message">Текст сообщения</param>
        public Task NotifyAsync(string userAccountName, NotificationMessage message, NotificationChannel channels, CancellationToken cancellationToken = default);
    }
}
