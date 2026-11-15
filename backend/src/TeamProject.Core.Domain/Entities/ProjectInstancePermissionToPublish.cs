using TeamProject.Domain.ValueObjects.ProjectInstance;

namespace TeamProject.Core.Domain.Entities
{
    public class ProjectInstancePermissionToPublish
    {
        private ProjectInstancePermissionToPublish()
        {
            // EF
        }

        internal ProjectInstancePermissionToPublish(InstanceId instanceId, bool publish, string? comment)
        {
            InstanceId = instanceId;

            Update(publish, comment);
        }

        public InstanceId InstanceId { get; private set; } = null!;

        public bool Publish { get; private set; }

        public string? Comment { get; private set; }

        public DateTime UpdatedAt { get; private set; }

        public void Update(bool publish, string? comment)
        {
            Publish = publish;
            Comment = comment;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
