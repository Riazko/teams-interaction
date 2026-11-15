namespace TeamProject.Integrations.Notifications
{
    public class NotificationServiceConfiguration
    {
        public NotificationServiceConfiguration()
        {

        }

        private string? baseUrl;
        private string? username;
        private string? password;
        private int? senderId;

        internal string GetBaseUrl() => baseUrl ?? throw new NotificationServiceException("BaseUrl is not set");
        internal string GetUsername() => username ?? throw new NotificationServiceException("Username is not set");
        internal string GetPassword() => password ?? throw new NotificationServiceException("Password is not set");
        internal int GetSenderId() => senderId ?? throw new NotificationServiceException("SenderId is not set");

        /// <summary>
        /// Задать адрес сервиса
        /// </summary>
        public void SetBaseUrl(string baseUrl)
        {
            this.baseUrl = baseUrl;
        }

        /// <summary>
        /// Использовать basic-аутентификацию при обращении к сервису
        /// </summary>
        public void UseBasicAuth(string username, string password)
        {
            this.username = username;
            this.password = password;
        }

        /// <summary>
        /// Задать идентификатор отправителя
        /// </summary>
        public void SetSenderId(int senderId)
        {
            this.senderId = senderId;
        }
    }
}
