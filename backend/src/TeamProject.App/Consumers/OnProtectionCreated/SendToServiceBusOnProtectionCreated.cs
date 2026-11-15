using TeamProject.Core.Domain.DbContexts;
using TeamProject.Domain.Events;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Integrations.ServiceBus.Contract;
using TeamProject.Modules.Users.Contract;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Consumers.OnProtectionCreated
{
    public class SendToServiceBusOnProtectionCreated(
        ICoreDbContext dbContext,
        IUsersModule usersModule,
        IServiceBusClient serviceBusClient) : IEventHandler<ProtectionCreated>
    {
        public async Task HandleAsync(ProtectionCreated eventData, CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(eventData.InstanceId, cancellationToken);

            if (projectInstance is null)
            {
                return;
            }

            var author = await usersModule.GetPersonByGuidAsync(eventData.CreatorId, cancellationToken);

            if (author is null)
            {
                return;
            }

            var teamlead = projectInstance.GetParticipants().Where(x => x.IsTeamLeader()).FirstOrDefault();

            AccountName? teamleadUsername = null;

            if (teamlead is not null)
            {
                var teamleadPerson = await teamlead.GetPersonAsync(cancellationToken);

                teamleadUsername = teamleadPerson.Account;
            }

            AccountName? customerUsername = null;

            if (projectInstance.Project.CustomerUserGuid is not null)
            {
                var customerPerson = await projectInstance.Project.GetCustomerAsync(cancellationToken);

                customerUsername = customerPerson.Account;
            }

            var invitedUsernames = new List<AccountName>();

            if (customerUsername is not null)
            {
                invitedUsernames.Add(customerUsername);
            }

            foreach (var expert in projectInstance.Experts)
            {
                var expertPerson = await expert.GetPersonAsync(cancellationToken);

                invitedUsernames.Add(expertPerson.Account);
            }

            await serviceBusClient.SendOnProjectInstanceProtectionCreatedAsync(eventData.InstanceId, projectInstance.Project.Title, projectInstance.Number, eventData, author.Account, teamleadUsername, invitedUsernames, cancellationToken);
        }
    }
}
