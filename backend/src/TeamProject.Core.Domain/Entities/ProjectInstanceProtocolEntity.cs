using TeamProject.Core.Domain.Contracts;
using TeamProject.Core.Domain.Services;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Users.Contract.Models;
using TeamProject.Shared;

namespace TeamProject.Core.Domain.Entities
{
    /// <summary>
    /// Протокол экспертной комиссии (для экземпляра проекта)
    /// </summary>
    public class ProjectInstanceProtocolEntity : FileContainingEntity, IHasUserDetails
    {
        private ProjectInstanceProtocolEntity()
        {
            // EF
        }

        internal ProjectInstanceProtocolEntity(InstanceId instanceId, UserGuid creatorId, UploadedFile file)
        {
            InstanceId = instanceId;
            CreatedAt = DateTime.UtcNow;
            CreatorId = creatorId;
            FileId = Guid.NewGuid();
            Filename = file.Name;
            AddFileForCreation(GetRelativePath(), file.Content);
        }

        public const int MAX_FILE_SIZE_IN_MEGABYTES = 30;
        public const int MAX_FILE_SIZE_IN_BYTES = MAX_FILE_SIZE_IN_MEGABYTES * 1024 * 1024;
        public readonly static string[] ALLOWED_FILE_EXTENSIONS = ["jpeg", "jpg", "png", "pdf", "doc", "docx", "odt"];

        public InstanceId InstanceId { get; private set; } = null!;

        public DateTime CreatedAt { get; private set; }

        public UserGuid CreatorId { get; private set; } = null!;

        public string Filename { get; private set; } = null!;

        public Guid FileId { get; private set; }

        private string GetRelativePath() => Path.Combine("documents", "prots", FileId.ToString().ToLower());

        public string GetFilePath(string rootPath)
        {
            return Path.Combine(rootPath, GetRelativePath());
        }

        public void ChangeFile(UserGuid creatorId, UploadedFile file)
        {
            var oldFilePath = GetRelativePath();

            CreatedAt = DateTime.UtcNow;
            CreatorId = creatorId;

            FileId = Guid.NewGuid();
            Filename = file.Name;

            AddFileForCreation(GetRelativePath(), file.Content);
            AddFileForDeletion(oldFilePath);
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
