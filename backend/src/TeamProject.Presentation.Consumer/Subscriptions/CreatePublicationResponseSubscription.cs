using TeamProject.Modules.Collaboration.Contract;

namespace TeamProject.Presentation.Consumer.Subscriptions
{
    internal class CreatePublicationResponseSubscription(ICollaborationModule collaborationModule) : IServiceBusConsumerSubscription
    {
        public string Entity => "PublicationResponse";

        public string Action => "Create";

        public async Task<bool> HandleAsync(string payload, CancellationToken cancellationToken)
        {
            return await collaborationModule.SavePublicationResponseAsync(payload, cancellationToken);
        }
    }
}
