using TeamProject.Domain.ValueObjects.User;
using TeamProject.Shared;

namespace TeamProject.Modules.Users.Contract.Events
{
    /// <summary>
    /// Изменилась аватарка пользователя
    /// </summary>
    /// <param name="UserGuid">Идентификатор пользователя</param>
    /// <param name="AvatarUrl">Путь к обновленной аватарке либо null при ее отсутствии</param>
    public record PersonAvatarChanged(UserGuid UserGuid, string? AvatarUrl) : IDomainEvent;
}
