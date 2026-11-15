using System.Collections.Immutable;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.Modules.Users.Grains.UserImpersonation
{
    /// <summary>
    /// Синглтон для хранения всех настроенных имперсонаций пользователей
    /// </summary>
    public interface IUserImpersonationGrain : IGrainWithGuidKey
    {
        Task<bool> HasImpersonationAsync(UserGuid userGuid, CancellationToken cancellationToken = default);

        Task<UserGuid> GetImpersonatedUserIdAsync(UserGuid userGuid, CancellationToken cancellationToken = default);

        /// <summary>
        /// Получить все настроенные имперсонации
        /// </summary>
        Task<ImmutableDictionary<Guid, Guid>> GetImpersonationsAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Включить настройку имперсонации для пользователя (пользователь будет работать в системе от чужого имени)
        /// </summary>
        Task EnableImpersonationAsync(UserGuid userGuid, UserGuid impersonationGuid, CancellationToken cancellationToken = default);

        /// <summary>
        /// Отключить имперсонацию для пользователя (пользователь снова станет работать в системе под своей учетной записью)
        /// </summary>
        Task DisableImpersonationAsync(UserGuid userGuid, CancellationToken cancellationToken = default);
    }
}
