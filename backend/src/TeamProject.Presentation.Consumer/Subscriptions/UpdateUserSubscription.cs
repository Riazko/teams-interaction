using System.Text.Json;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Users.Contract;
using TeamProject.Modules.Users.Contract.Commands;
using TeamProject.Projects.Contract;

namespace TeamProject.Presentation.Consumer.Subscriptions
{
    internal class UpdateUserSubscription(
        IUsersModule usersModule,
        IProjectsModuleAPI projectsModule) : IServiceBusConsumerSubscription
    {
        public string Entity => "User";

        public string Action => "Update";

        public async Task<bool> HandleAsync(string payload, CancellationToken cancellationToken)
        {
            var command = ParseMessagePayload(payload);

            if (command is null)
            {
                return false;
            }

            var success = await usersModule.UpdateUserAsync(command, cancellationToken);

            try
            {
                await projectsModule.UpdateCustomerPersonsAsync(command.UserGuid, command.FullName, command.EmailAddress, command.PhoneNumber, cancellationToken);
            }
            catch { }

            try
            {
                await projectsModule.UpdateExpertPersonsAsync(command.UserGuid, command.FullName, command.EmailAddress, command.PhoneNumber, cancellationToken);
            }
            catch { }

            return success;
        }

        private static UpdateUserComand? ParseMessagePayload(string payload)
        {
            try
            {
                using JsonDocument jsonDoc = JsonDocument.Parse(payload);

                var personId = new UserGuid(jsonDoc.RootElement.GetProperty("guid").GetGuid());

                var lastName = jsonDoc.RootElement.GetProperty("lastName").GetString();
                var firstName = jsonDoc.RootElement.GetProperty("firstName").GetString();
                var middleName = jsonDoc.RootElement.GetProperty("middleName").GetString();

                var fullname = string.Join(' ', lastName, firstName, middleName);

                var strEmail = jsonDoc.RootElement.GetProperty("email").GetString();
                EmailAddress? email = string.IsNullOrEmpty(strEmail) ? null : EmailAddress.From(strEmail);

                var strPhone = jsonDoc.RootElement.GetProperty("phone").GetString();
                PhoneNumber? phone = string.IsNullOrEmpty(strPhone) ? null : PhoneNumber.From(strPhone);

                return new UpdateUserComand(personId, fullname, email, phone);
            }
            catch
            {
                return null;
            }
        }
    }
}
