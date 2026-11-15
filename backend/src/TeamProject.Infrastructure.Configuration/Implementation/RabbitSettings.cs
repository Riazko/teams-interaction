using TeamProject.Platform.Settings;

namespace TeamProject.Infrastructure.Configuration.Implementation
{
    internal class RabbitSettings : IRabbitSettings
    {
        public string Host { get; set; } = null!;

        public ushort Port { get; set; }

        public string VirtualHost { get; set; } = null!;

        public string Username { get; set; } = null!;

        public string Password { get; set; } = null!;
    }
}
