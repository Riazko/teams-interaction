using TeamProject.Infrastructure.Orleans.Storage;

namespace TeamProject.Infrastructure.FeatureFlags.Data
{
    internal class FeatureFlagEntity : IOrleansEntity
    {
        private FeatureFlagEntity()
        {
            // EF
        }

        public FeatureFlagEntity(string id, string description, bool isEnabled)
        {
            Id = id;
            Description = description;
            IsEnabled = isEnabled;

            CreatedAt = DateTime.UtcNow;
            Version = EntityVersion.Initial;
        }

        public string Id { get; set; } = null!;

        public string Description { get; set; } = null!;

        public bool IsEnabled { get; set; }

        public DateTime CreatedAt { get; private set; }

        public DateTime? UpdatedAt { get; set; }

        public EntityVersion Version { get; set; } = null!;
    }
}
