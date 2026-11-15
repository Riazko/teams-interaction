using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.Core.Domain.Auth
{
    public interface IAuthenticatedOriginalUser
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
    }
}
