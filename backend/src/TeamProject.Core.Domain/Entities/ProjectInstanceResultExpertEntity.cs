using TeamProject.Domain.ValueObjects.ProjectInstance;

namespace TeamProject.Core.Domain.Entities
{
    public class ProjectInstanceResultExpertEntity
    {
        public Guid Id { get; set; }

        public InstanceId InstanceId { get; set; } = null!;

        public string Fullname { get; set; } = null!;

        public string OrganizationName { get; set; } = null!;

        public string Position { get; set; } = null!;

        public string? Feedback { get; set; }
    }
}
