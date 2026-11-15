using TeamProject.Integrations.Users.Contract.Models;

namespace TeamProject.Integrations.Users.Models
{
    internal record ExternalUser(string Username, Guid PersonId, string? PersonLastName, string? PersonFirstName, string? PersonMiddleName, string PersonName, string? EmailAddress, bool IsExternal) : IExternalUser;
}
