using TeamProject.Core.Domain.Contracts;
using TeamProject.Core.Domain.Services;
using TeamProject.Domain.ValueObjects.Subgroup;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Users.Contract.Models;

namespace TeamProject.Core.Domain.Entities
{
    public class SubgroupProtocolEntity : IHasUserDetails
    {
        private SubgroupProtocolEntity()
        {
            // EF
        }

        public SubgroupProtocolEntity(SubgroupId subgroupId, UserGuid creatorId, string filename)
        {
            SubgroupId = subgroupId;

            CreatedAt = DateTime.UtcNow;
            CreatorId = creatorId;
            
            Filename = filename;
        }

        public SubgroupId SubgroupId { get; private set; } = null!;

        public DateTime CreatedAt { get; private set; }

        public UserGuid CreatorId { get; private set; } = null!;

        public string Filename { get; private set; } = null!;

        public int FileId { get; private set; }

        public string GetFilePath(string rootPath)
        {
            return Path.Combine(rootPath, "documents", "prots", FileId.ToString());
        }

        public void ChangeFile(UserGuid creatorId, string filename)
        {
            CreatedAt = DateTime.UtcNow;
            CreatorId = creatorId;

            Filename = filename;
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
