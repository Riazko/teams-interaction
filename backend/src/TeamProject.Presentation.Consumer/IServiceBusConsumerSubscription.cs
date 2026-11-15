namespace TeamProject.Presentation.Consumer
{
    internal interface IServiceBusConsumerSubscription
    {
        string Entity { get; }

        string Action { get; }

        Task<bool> HandleAsync(string payload, CancellationToken cancellationToken);
    }
}
