using TeamProject.Infrastructure.Orleans.Storage;

namespace TeamProject.Modules.Users.Data.Entities
{
    internal class SystemUserEntity : IOrleansEntity
    {
        private SystemUserEntity()
        {
            // EF
        }

        public SystemUserEntity(string username, string passwordHash)
        {
            Username = username;
            PasswordHash = passwordHash;
            CreatedAt = DateTime.UtcNow;
            Version = EntityVersion.Initial;
        }

        public string Username { get; private set; } = null!;

        public string PasswordHash { get; private set; } = null!;

        public DateTime CreatedAt { get; private set; }

        public DateTime? UpdatedAt { get; set; }

        public EntityVersion Version { get; set; } = null!;
    }
}
