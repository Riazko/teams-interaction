namespace TeamProject.Platform.Settings
{
    public interface IPostgresSettings
    {
        string Host { get; }

        ushort Port { get; }

        string DatabaseName { get; }

        string Username { get; }

        string Password { get; }

        string ConnectionString { get; }

        /// <summary>
        /// Логировать sql запросы?
        /// </summary>
        bool LogSqlQueries { get; }
    }
}
