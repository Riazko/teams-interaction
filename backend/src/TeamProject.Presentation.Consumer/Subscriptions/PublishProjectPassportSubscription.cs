using TeamProject.Projects.Contract;

namespace TeamProject.Presentation.Consumer.Subscriptions
{
    internal class PublishProjectPassportSubscription(IProjectsModuleAPI projectsModule) : IServiceBusConsumerSubscription
    {
        public string Entity => "ProjectPassport";

        public string Action => "Publish";

        public async Task<bool> HandleAsync(string payload, CancellationToken cancellationToken)
        {
            return await projectsModule.UpdateProjectAsync(payload, cancellationToken);
        }
    }
}
