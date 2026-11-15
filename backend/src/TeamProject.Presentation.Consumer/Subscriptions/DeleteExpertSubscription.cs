using TeamProject.Projects.Contract;

namespace TeamProject.Presentation.Consumer.Subscriptions
{
    internal class DeleteExpertSubscription(IProjectsModuleAPI projectsModule) : IServiceBusConsumerSubscription
    {
        public string Entity => "ProjectExpert";

        public string Action => "Delete";

        public async Task<bool> HandleAsync(string payload, CancellationToken cancellationToken)
        {
            return await projectsModule.RemoveExpertAsync(payload, cancellationToken);
        }
    }
}
