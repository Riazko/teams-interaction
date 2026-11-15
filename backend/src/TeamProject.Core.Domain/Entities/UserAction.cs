using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.Contracts;
using TeamProject.Core.Domain.Services;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Users.Contract.Models;

namespace TeamProject.Core.Domain.Entities
{
    /// <summary>
    /// Запись в журнале действий пользователей
    /// </summary>
    public class UserAction : IHasUserDetails
    {
        private UserAction()
        {
            // EF
        }

        [Obsolete("Метод для миграции данных")]
        public UserAction(DateTime createdAt, string description)
        {
            CreatedAt = createdAt;
            Description = description;
        }

        public UserAction(IAuthenticatedUser user, InstanceId instanceId, string description)
        {
            CreatedAt = DateTime.UtcNow;
            UserGuid = user.Guid;
            InstanceId = instanceId;
            Description = description;
        }

        public long Id { get; private set; }

        public DateTime CreatedAt { get; private set; }

        public int? UserId { get; private set; }

        public UserGuid? UserGuid { get; private set; }

        public InstanceId? InstanceId { get; private set; }

        public string Description { get; private set; } = null!;

        private IUserDetailsAccessor? userDetailsAccessor;

        public void InjectService(IUserDetailsAccessor userDetailsAccessor) => this.userDetailsAccessor = userDetailsAccessor;

        /// <summary>
        /// Получить сведения об инициаторе
        /// </summary>
        public async Task<PersonDetails> GetInitiatorAsync(CancellationToken cancellationToken = default)
        {
            if (userDetailsAccessor is null)
            {
                throw new InvalidOperationException("Модуль \"Пользователи\" не инициализирован");
            }

            if (UserGuid is not null)
            {
                return await userDetailsAccessor.GetAsync(UserGuid, cancellationToken);
            }
            else
            {
                throw new InvalidOperationException("Идентификатор пользователя не указан");
            }
        }
    }
}
