using System.Collections.Immutable;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.Modules.Users.Contract.Submodules
{
    public interface IUsersImpersonationSubmodule
    {
        /// <summary>
        /// Получить сведения об настроенных имперсонациях
        /// </summary>
        Task<ImmutableDictionary<UserGuid, UserGuid>> GetImpersonationsAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Включить настройку имперсонации для пользователя (пользователь будет работать в системе от чужого имени)
        /// </summary>
        Task EnableAsync(UserGuid userGuid, UserGuid impersonationGuid, CancellationToken cancellationToken = default);

        /// <summary>
        /// Отключить имперсонацию для пользователя (пользователь снова станет работать в системе под своей учетной записью)
        /// </summary>
        Task DisableAsync(UserGuid userGuid, CancellationToken cancellationToken = default);
    }
}
