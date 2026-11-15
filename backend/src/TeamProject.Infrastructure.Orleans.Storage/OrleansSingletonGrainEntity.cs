namespace TeamProject.Infrastructure.Orleans.Storage
{
    internal class OrleansSingletonGrainEntity : IOrleansEntity
    {
        private OrleansSingletonGrainEntity()
        {
            // EF
        }

        public OrleansSingletonGrainEntity(string name)
        {
            Name = name;
            CreatedAt = DateTime.UtcNow;
            Version = EntityVersion.Initial;
        }

        /// <summary>
        /// Имя grain state
        /// </summary>
        public string Name { get; set; } = null!;

        public string? Payload { get; set; }

        public DateTime CreatedAt { get; private set; }

        public DateTime? UpdatedAt { get; set; }

        public EntityVersion Version { get; set; } = null!;
    }
}
