using TeamProject.Domain.ValueObjects.ProjectInstance;

namespace TeamProject.Core.Domain.Entities
{
    public class ProjectInstanceExpertInviteEntity
    {
        private ProjectInstanceExpertInviteEntity()
        {
            // EF
        }

        internal ProjectInstanceExpertInviteEntity(InstanceId instanceId, Guid userId)
        {
            InstanceId = instanceId;
            UserId = userId;
            CreatedAt = DateTime.UtcNow;
        }

        public InstanceId InstanceId { get; set; } = null!;

        public Guid UserId { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? SentAt { get; private set; }

        /// <summary>
        /// Отметить приглашение как "отправленное в ЛКП"
        /// </summary>
        public void MarkAsSent()
        {
            SentAt = DateTime.UtcNow;
        }
    }
}
