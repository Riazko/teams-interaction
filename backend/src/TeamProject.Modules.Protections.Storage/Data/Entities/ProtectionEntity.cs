using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.Modules.Protections.Storage.Data.Entities
{
    internal class ProtectionEntity
    {
        //private ProtectionEntity()
        //{
        //    // EF
        //}

        //public ProtectionEntity(InstanceId instanceId, UserGuid creatorId, DateOnly date, TimeRange timeRange, string location, bool online)
        //{
        //    InstanceId = instanceId;
        //    CreatorId = creatorId;
        //    CreatedAt = DateTime.UtcNow;
        //    Date = date;
        //    BeginTime = timeRange.Beginning;
        //    EndTime = timeRange.Ending;
        //    Location = location;
        //    Online = online;
        //}

        public InstanceId InstanceId { get; set; } = null!;

        public DateTime CreatedAt { get; set; }

        public UserGuid CreatorId { get; set; } = null!;

        public DateOnly Date { get; set; }

        public TimeOnly BeginTime { get; set; }

        public TimeOnly EndTime { get; set; }

        public string Location { get; set; } = null!;

        public bool Online { get; set; }

        public string? Comment { get; set; }


        public TimeRange TimeRange => new(BeginTime, EndTime);
    }
}
