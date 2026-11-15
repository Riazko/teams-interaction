using TeamProject.Core.Domain.Contracts;
using TeamProject.Core.Domain.Services;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Users.Contract.Models;

namespace TeamProject.Core.Domain.Entities
{
    /// <summary>
    /// Сообщение в обсуждениях
    /// </summary>
    public class DiscussionMessage : IHasUserDetails
    {
        private DiscussionMessage()
        {
            // EF
        }

        public DiscussionMessage(InstanceId instanceId, Guid? parentMessageId, UserGuid creatorId, string message)
        {
            Id = Guid.NewGuid();
            CreatedAt = DateTime.UtcNow;
            CreatorId = creatorId;
            InstanceId = instanceId;
            ParentId = parentMessageId;
            Message = message;
        }

        public Guid Id { get; private set; }

        public DateTime CreatedAt { get; private set; }

        public UserGuid CreatorId { get; private set; } = null!;

        public InstanceId InstanceId { get; private set; } = null!;

        public Guid? ParentId { get; private set; }

        public string Message { get; set; } = null!;

        private IUserDetailsAccessor? userDetailsAccessor;

        public void InjectService(IUserDetailsAccessor userDetailsAccessor) => this.userDetailsAccessor = userDetailsAccessor;

        /// <summary>
        /// Получить сведения о создателе
        /// </summary>
        public async Task<PersonDetails> GetCreatorAsync(CancellationToken cancellationToken = default)
        {
            if (userDetailsAccessor is null)
            {
                throw new InvalidOperationException("Модуль \"Пользователи\" не инициализирован");
            }

            return await userDetailsAccessor.GetAsync(CreatorId, cancellationToken);
        }
    }
}