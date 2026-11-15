using TeamProject.Modules.Teams.Contract;

namespace TeamProject.Presentation.Consumer.Subscriptions
{
    internal class DeleteTeamSubscription(ITeamsModule teamsModule) : IServiceBusConsumerSubscription
    {
        public string Entity => "ProjectCommandAdmission";

        public string Action => "CommandDelete";

        public async Task<bool> HandleAsync(string payload, CancellationToken cancellationToken)
        {
            return await teamsModule.DeleteSubgroupAsync(payload, cancellationToken);
        }
    }
}
