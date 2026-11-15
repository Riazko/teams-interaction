using TeamProject.Integrations.ServiceBus;

namespace TeamProject.Infrastructure.Configuration.Implementation
{
    internal class ServiceBusPublisherSettings : IServiceBusPublisherSettings
    {
        public string BaseUrl { get; set; } = null!;

        public string AuthKey { get; set; } = null!;

        public IServiceBusPublisherChannels Channels => channels;

        private readonly ServiceBusPublisherChannels channels = new();

        private class ServiceBusPublisherChannels : IServiceBusPublisherChannels
        {
            public string Partners { get; set; } = null!;

            public string Certificates { get; set; } = null!;
        }

        public void SetPartnersChannelName(string channelName) => channels.Partners = channelName;

        public void SetCertificatesChannelName(string channelName) => channels.Certificates = channelName;
    }
}
