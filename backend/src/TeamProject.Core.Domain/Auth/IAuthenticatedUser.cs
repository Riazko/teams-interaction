using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.Core.Domain.Auth
{
    public interface IAuthenticatedUser
    {
        public UserGuid Guid { get; }

        /// <summary>
        /// Право просматривать любые данные
        /// </summary>
        public bool IsReader { get; }

        /// <summary>
        /// Пользователь является администратором и может делать практически все, что не нарушает бизнес-логики
        /// </summary>
        public bool IsAdmin { get; }

        /// <summary>
        /// Разрешения
        /// </summary>
        public UserPermissions Permissions { get; }

        /// <summary>
        /// Получить оригинального пользователя без учета имперсонации
        /// </summary>
        public IAuthenticatedOriginalUser GetOriginalUser();
    }
}
