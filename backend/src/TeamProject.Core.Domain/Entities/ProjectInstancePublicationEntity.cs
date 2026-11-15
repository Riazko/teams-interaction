using TeamProject.Core.Domain.Contracts;
using TeamProject.Core.Domain.Services;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Users.Contract.Models;

namespace TeamProject.Core.Domain.Entities
{
    /// <summary>
    /// Сведения о последней публикации результатов проекта
    /// </summary>
    public class ProjectInstancePublicationEntity : IHasUserDetails
    {
        private ProjectInstancePublicationEntity()
        {
            // EF
        }

        internal ProjectInstancePublicationEntity(InstanceId instanceId, UserGuid creatorId, string? role)
        {
            InstanceId = instanceId;
            CreatorId = creatorId;
            Role = role;

            PublishedAt = DateTime.UtcNow;
        }

        public InstanceId InstanceId { get; private set; } = null!;

        public DateTime PublishedAt { get; private set; }

        public UserGuid CreatorId { get; private set; } = null!;

        public string? Role { get; private set; } = null!;

        public string? Comment { get; private set; }

        /// <summary>
        /// Обновить сведения о публикации документов
        /// </summary>
        public ProjectInstancePublicationEntity Republish(UserGuid creatorId, string? role)
        {
            PublishedAt = DateTime.UtcNow;

            CreatorId = creatorId;
            Role = role;

            return this;
        }

        /// <summary>
        /// Комментарий от опубликовавшего документы пользователя
        /// </summary>
        public ProjectInstancePublicationEntity SetComment(string? comment)
        {
            Comment = comment;

            return this;
        }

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
