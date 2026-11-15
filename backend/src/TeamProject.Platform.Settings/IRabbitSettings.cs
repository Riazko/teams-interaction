namespace TeamProject.Platform.Settings
{
    /// <summary>
    /// Настройки подключения к серверу RabbitMQ
    /// </summary>
    public interface IRabbitSettings
    {
        string Host { get; }

        ushort Port { get; }
        
        string VirtualHost { get; }

        string Username { get; }

        string Password { get; }
    }
}
