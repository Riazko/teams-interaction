namespace TeamProject.Domain.ValueObjects.Project
{
    [JsonConverter(typeof(ProjectCategoryJsonConverter))]
    public sealed class ProjectCategory : IEquatable<ProjectCategory>
    {
        private const string CODE_APPLIED = "APPLIED";
        private const string CODE_THEORETICAL = "THEORETICAL";

        public static readonly int DB_FIELD_MAX_LENGTH = Math.Max(CODE_APPLIED.Length, CODE_THEORETICAL.Length);

        private readonly string code;

        private ProjectCategory(string code)
        {
            this.code = code;
        }

        public override string ToString()
        {
            return code.ToString();
        }

        public override int GetHashCode()
        {
            return code.GetHashCode();
        }

        public override bool Equals(object? obj)
        {
            return Equals(obj as ProjectCategory);
        }

        public bool Equals(ProjectCategory? other)
        {
            if (other is null)
            {
                return false;
            }

            return code == other.code;
        }

        public static bool operator ==(ProjectCategory left, ProjectCategory right) => left.Equals(right);

        public static bool operator !=(ProjectCategory left, ProjectCategory right) => !left.Equals(right);

        /// <summary>
        /// Прикладной (практико-ориентированный)
        /// </summary>
        public static readonly ProjectCategory APPLIED = new(CODE_APPLIED);

        /// <summary>
        /// Исследовательский
        /// </summary>
        public static readonly ProjectCategory THEORETICAL = new(CODE_THEORETICAL);

        public static ProjectCategory Parse(string code)
        {
            if (code == CODE_APPLIED)
            {
                return APPLIED;
            }
            else if (code == CODE_THEORETICAL)
            {
                return THEORETICAL;
            }
            else
            {
                throw new ArgumentException("Unknown project category code");
            }
        }

        internal class ProjectCategoryJsonConverter : StringValueObjectJsonConverter<ProjectCategory>
        {
            public ProjectCategoryJsonConverter() : base(Parse, x => x.ToString()) { }
        }
    }
}
