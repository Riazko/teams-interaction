namespace TeamProject.Projects.Domain.Entities
{
    public class ProjectAttachmentEntity
    {
        public ProjectAttachmentEntity()
        {

        }

        public ProjectAttachmentEntity(int id, string name, Uri link)
        {
            Id = id;
            Name = name;
            Link = link;
        }

        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public Uri Link { get; set; } = null!;
    }
}
