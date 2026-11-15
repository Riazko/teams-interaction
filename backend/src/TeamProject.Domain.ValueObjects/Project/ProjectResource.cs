namespace TeamProject.Domain.ValueObjects.Project
{
    public class ProjectResource : IEquatable<ProjectResource>
    {
        [JsonConstructor]
        public ProjectResource(string name, string? description)
        {
            Name = name;
            Description = description;
        }

        public ProjectResource(string name)
        {
            Name = name;
        }

        public string Name { get; private set; }

        public string? Description { get; private set; }

        public override int GetHashCode()
        {
            return string.IsNullOrEmpty(Description) ? Name.GetHashCode() : HashCode.Combine(Name.GetHashCode(), Description.GetHashCode());
        }

        public override bool Equals(object? obj)
        {
            return Equals(obj as ProjectResource);
        }

        public bool Equals(ProjectResource? other)
        {
            if (other is null)
            {
                return false;
            }

            return Name == other.Name && Description == other.Description;
        }

        public static bool operator ==(ProjectResource left, ProjectResource right) => left.Equals(right);

        public static bool operator !=(ProjectResource left, ProjectResource right) => !left.Equals(right);
    }
}
