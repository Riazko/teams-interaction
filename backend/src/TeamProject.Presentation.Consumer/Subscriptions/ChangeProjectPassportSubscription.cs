using TeamProject.Projects.Contract;

namespace TeamProject.Presentation.Consumer.Subscriptions
{
    internal class ChangeProjectPassportSubscription(IProjectsModuleAPI projectsModule) : IServiceBusConsumerSubscription
    {
        public string Entity => "ProjectPassport";

        public string Action => "Change";

        public async Task<bool> HandleAsync(string payload, CancellationToken cancellationToken)
        {
            return await projectsModule.UpdateProjectAsync(payload, cancellationToken);
        }
    }
}
