using System.Text.Json;
using TeamProject.Domain.ValueObjects.Organization;
using TeamProject.Modules.Companies.Contract;

namespace TeamProject.Presentation.Consumer.Subscriptions
{
    internal class UpdateCompanySubscription(ICompaniesModule companiesModule) : IServiceBusConsumerSubscription
    {
        public string Entity => "Org";

        public string Action => "Update";

        public async Task<bool> HandleAsync(string payload, CancellationToken cancellationToken)
        {
            var command = ParseCommand(payload);

            var company = companiesModule.GetCompanyById(command.Id);

            await company.UpdateAsync(command.DisplayedName, command.Inn, cancellationToken);

            return true;
        }

        private record UpdateForCompany(OrganizationId Id, INN Inn, OrganizationName DisplayedName);

        private static UpdateForCompany ParseCommand(string payload)
        {
            using JsonDocument jsonDoc = JsonDocument.Parse(payload);

            var id = jsonDoc.RootElement.GetProperty("guid").GetGuid();
            var inn = jsonDoc.RootElement.GetProperty("inn").GetString() ?? throw new ArgumentException("Не указан ИНН организации");
            var title = jsonDoc.RootElement.GetProperty("title").GetString() ?? throw new ArgumentException("Не указано название организации");

            var companyId = new OrganizationId(id);
            var companyInn = new INN(inn);
            var companyName = new OrganizationName(title);

            return new(companyId, companyInn, companyName);
        }
    }
}
