using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.Modules.Users.Contract.Commands
{
    public record UpdateUserComand(UserGuid UserGuid, string FullName, EmailAddress? EmailAddress, PhoneNumber? PhoneNumber);
}
