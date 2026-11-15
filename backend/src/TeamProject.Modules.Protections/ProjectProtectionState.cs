using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.Modules.Protections
{
    [GenerateSerializer]
    internal class ProjectProtectionState
    {
        [Id(0)]
        public DateTime CreatedAt { get; set; }

        [Id(1)]
        public UserGuid CreatorId { get; set; } = null!;

        [Id(2)]
        public DateOnly Date { get; set; }

        [Id(3)]
        public TimeOnly BeginTime { get; set; }

        [Id(4)]
        public TimeOnly EndTime { get; set; }

        [Id(5)]
        public bool Online { get; set; }

        [Id(6)]
        public string Location { get; set; } = null!;

        [Id(7)]
        public string? Comment { get; set; }
    }
}
