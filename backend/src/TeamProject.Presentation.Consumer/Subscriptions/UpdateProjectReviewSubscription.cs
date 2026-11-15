using TeamProject.Modules.Collaboration.Contract;

namespace TeamProject.Presentation.Consumer.Subscriptions
{
    internal class UpdateProjectReviewSubscription(ICollaborationModule collaborationModule) : IServiceBusConsumerSubscription
    {
        public string Entity => "ProjectReview";

        public string Action => "Update";

        public async Task<bool> HandleAsync(string payload, CancellationToken cancellationToken)
        {
            return await collaborationModule.SaveProjectInstanceReviewAsync(payload, cancellationToken);
        }
    }
}
