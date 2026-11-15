namespace TeamProject.Platform.Settings
{
    /// <summary>
    /// Настройки хостинга этого приложения
    /// </summary>
    public interface IHostingSettings
    {
        /// <summary>
        /// Базовый адрес API
        /// </summary>
        string ApiBaseUrl { get; }
    }
}
