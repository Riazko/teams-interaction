using TeamProject.Platform.Settings;

namespace TeamProject.Infrastructure.Configuration.Implementation
{
    public class HostingSettings : IHostingSettings
    {
        public string ApiBaseUrl { get; set; } = null!;
    }
}
