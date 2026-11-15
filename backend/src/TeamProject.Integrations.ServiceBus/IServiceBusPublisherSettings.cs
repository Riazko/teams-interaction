namespace TeamProject.Integrations.ServiceBus
{
    public interface IServiceBusPublisherSettings
    {
        string BaseUrl { get; }

        string AuthKey { get; }

        IServiceBusPublisherChannels Channels { get; }
    }
}
