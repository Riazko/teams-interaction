using TeamProject.Infrastructure.Orleans.Storage;

namespace TeamProject.Modules.Users.Data.Entities
{
    internal class UserImpersonationEntity : IOrleansEntity
    {
        private UserImpersonationEntity()
        {
            // EF
        }

        public UserImpersonationEntity(string? payload)
        {
            Payload = payload;
            CreatedAt = DateTime.UtcNow;
            Version = EntityVersion.Initial;
        }

        public string? Payload { get; set; }

        public DateTime CreatedAt { get; private set; }

        public DateTime? UpdatedAt { get; set; }

        public EntityVersion Version { get; set; } = null!;
    }
}
