namespace TeamProject.Presentation.Consumer
{
    public interface IServiceBusConsumerSettings
    {
        string BaseUrl { get; }

        string AuthKey { get; }

        string[] Channels { get; }
    }
}
