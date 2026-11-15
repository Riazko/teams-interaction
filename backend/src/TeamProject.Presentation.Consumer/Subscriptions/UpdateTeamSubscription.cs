using TeamProject.Modules.Teams.Contract;

namespace TeamProject.Presentation.Consumer.Subscriptions
{
    internal class UpdateTeamSubscription(ITeamsModule teamsModule) : IServiceBusConsumerSubscription
    {
        public string Entity => "ProjectCommandAdmission";

        public string Action => "CommandInteraction";

        public async Task<bool> HandleAsync(string payload, CancellationToken cancellationToken)
        {
            return await teamsModule.UpdateSubgroupAsync(payload, cancellationToken);
        }
    }
}
