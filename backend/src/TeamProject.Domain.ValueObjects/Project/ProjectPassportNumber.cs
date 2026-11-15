namespace TeamProject.Domain.ValueObjects.Project
{
    /// <summary>
    /// Номер паспорта проекта
    /// </summary>
    [JsonConverter(typeof(ProjectPassportNumberJsonConverter))]
    public sealed class ProjectPassportNumber(string value) : IEquatable<ProjectPassportNumber>
    {
        public string Value => value;

        public override string ToString()
        {
            return Value.ToString();
        }

        public override int GetHashCode()
        {
            return Value.GetHashCode();
        }

        public override bool Equals(object? obj)
        {
            return Equals(obj as ProjectPassportNumber);
        }

        public bool Equals(ProjectPassportNumber? other)
        {
            if (other is null)
            {
                return false;
            }

            return Value == other.Value;
        }

        public static bool operator ==(ProjectPassportNumber? left, ProjectPassportNumber? right) => left is null ? right is null : left.Equals(right);

        public static bool operator !=(ProjectPassportNumber? left, ProjectPassportNumber? right) => !(left is null ? right is null : left.Equals(right));

        internal class ProjectPassportNumberJsonConverter : StringValueObjectJsonConverter<ProjectPassportNumber>
        {
            public ProjectPassportNumberJsonConverter() : base(x => new ProjectPassportNumber(x), x => x.Value) { }
        }
    }
}
