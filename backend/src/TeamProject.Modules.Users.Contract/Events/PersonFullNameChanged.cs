using TeamProject.Domain.ValueObjects.User;
using TeamProject.Shared;

namespace TeamProject.Modules.Users.Contract.Events
{
    public record PersonFullNameChanged(UserGuid UserGuid, string FullName) : IDomainEvent;
}
