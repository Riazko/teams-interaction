using TeamProject.Core.Domain.Contracts;
using TeamProject.Core.Domain.Services;
using TeamProject.Domain.ValueObjects.Notification;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Users.Contract;
using TeamProject.Modules.Users.Contract.Models;

namespace TeamProject.Core.Domain.Entities
{
    /// <summary>
    /// Уведомление для участника проекта
    /// </summary>
    public class Notification : IHasUserDetails
    {
        private Notification()
        {
            // EF
        }

        public Notification(UserGuid adresseeId, InstanceId instanceId, NotificationType notificationType, string message)
        {
            Id = Guid.NewGuid();
            CreatedAt = DateTime.UtcNow;

            AdresseeId = adresseeId;
            WorkspaceId = instanceId;
            TypeId = notificationType;
            Message = message;
        }

        public Guid Id { get; private set; }

        public DateTime CreatedAt { get; private set; }

        public string Message { get; private set; } = null!;

        public UserGuid AdresseeId { get; private set; } = null!;

        public InstanceId WorkspaceId { get; private set; } = null!;

        public NotificationType TypeId { get; private set; } = null!;

        public DateTime? SentAt { get; private set; }

        public void MarkAsSent()
        {
            SentAt ??= DateTime.UtcNow;
        }

        private IUserDetailsAccessor? userDetailsAccessor;

        public void InjectService(IUserDetailsAccessor userDetailsAccessor) => this.userDetailsAccessor = userDetailsAccessor;

        /// <summary>
        /// Получить сведения о получателе
        /// </summary>
        public async Task<PersonDetails> GetAddresseeAsync(CancellationToken cancellationToken = default)
        {
            if (userDetailsAccessor is null)
            {
                throw new InvalidOperationException("Модуль \"Пользователи\" не инициализирован");
            }

            return await userDetailsAccessor.GetAsync(AdresseeId, cancellationToken);
        }
    }
}
