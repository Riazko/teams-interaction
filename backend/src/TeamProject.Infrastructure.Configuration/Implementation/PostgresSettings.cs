using TeamProject.Platform.Settings;

namespace TeamProject.Infrastructure.Configuration.Implementation
{
    internal class PostgresSettings : IPostgresSettings
    {
        public string Host { get; set; } = null!;

        public ushort Port { get; set; }

        public string DatabaseName { get; set; } = null!;

        public string Username { get; set; } = null!;

        public string Password { get; set; } = null!;

        public string ConnectionString => $"Host={Host};Port={Port};Database={DatabaseName};Username={Username};Password={Password};";

        public bool LogSqlQueries { get; set; } = false;
    }
}
