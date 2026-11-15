using TeamProject.Modules.Collaboration.Contract;

namespace TeamProject.Presentation.Consumer.Subscriptions
{
    internal class CreateProjectReviewSubscription(ICollaborationModule collaborationModule) : IServiceBusConsumerSubscription
    {
        public string Entity => "ProjectReview";

        public string Action => "Create";

        public async Task<bool> HandleAsync(string payload, CancellationToken cancellationToken)
        {
            return await collaborationModule.SaveProjectInstanceReviewAsync(payload, cancellationToken);
        }
    }
}
