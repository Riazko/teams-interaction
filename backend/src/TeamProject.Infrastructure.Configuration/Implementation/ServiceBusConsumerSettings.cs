using TeamProject.Presentation.Consumer;

namespace TeamProject.Infrastructure.Configuration.Implementation
{
    public class ServiceBusConsumerSettings : IServiceBusConsumerSettings
    {
        public string BaseUrl { get; set; } = null!;

        public string AuthKey { get; set; } = null!;

        public string[] Channels { get; set; } = null!;
    }
}
