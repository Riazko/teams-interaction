using TeamProject.Domain.ValueObjects.GitLab;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Infrastructure.Orleans.Storage;
using TeamProject.Platform.FileStorage;

namespace TeamProject.Modules.Users.Data.Entities
{
    public class UserEntity : IOrleansEntity
    {
        private UserEntity()
        {
            // EF
        }

        public UserEntity(UserGuid userGuid, AccountName account, string fullName)
        {
            Account = account;
            FullName = fullName;
            UserGuid = userGuid;

            CreatedAt = DateTime.UtcNow;
            Version = EntityVersion.Initial;
        }

        public int Id { get; private set; }

        public AccountName Account { get; private set; } = null!;

        public UserGuid UserGuid { get; set; } = null!;

        public string FullName { get; set; } = null!;

        public string? AvatarFileName { get; set; }

        public EmailAddress? EmailAddress { get; set; }

        public PhoneNumber? PhoneNumber { get; set; }

        public EmailAddress? ExternalEmailAddress { get; set; }

        public TeacherKey? TeacherKey { get; set; }

        public GitLabUserId? GitLabId { get; set; }

        public bool IsExternal { get; set; }

        public UserPermissions Permissions { get; set; }

        public DateTime? AdvertClosedAt { get; set; }

        public DateTime? BotModalClosedAt { get; set; }

        /// <summary>
        /// Дата и время создания внутренней учетной записи пользователя
        /// </summary>
        public DateTime CreatedAt { get; private set; }

        /// <summary>
        /// Дата и время обновления данных
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Версия записи
        /// </summary>
        public EntityVersion Version { get; set; } = null!;

        /// <summary>
        /// Получить URL аватарки
        /// </summary>
        public async Task<Uri?> GetAvatarUriAsync(IFileStorage fileStorage, CancellationToken cancellationToken = default)
        {
            if (!string.IsNullOrWhiteSpace(AvatarFileName))
            {
                return await fileStorage.GetRelativeUrl(FileContext.Avatars, AvatarFileName, cancellationToken);
            }
            return null;
        }
    }
}
