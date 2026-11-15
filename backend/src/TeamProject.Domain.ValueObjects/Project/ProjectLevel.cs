using System.Diagnostics.CodeAnalysis;

namespace TeamProject.Domain.ValueObjects.Project
{
    /// <summary>
    /// Уровень проекта: A, B, C
    /// </summary>
    [JsonConverter(typeof(ProjectLevelJsonConverter))]
    public sealed class ProjectLevel : IEquatable<ProjectLevel>
    {
        private readonly string code;

        private ProjectLevel(string code)
        {
            this.code = code;
        }

        public override string ToString()
        {
            return code;
        }

        public override int GetHashCode()
        {
            return code.GetHashCode();
        }

        public override bool Equals(object? obj)
        {
            return Equals(obj as ProjectLevel);
        }

        public bool Equals(ProjectLevel? other)
        {
            if (other is null)
            {
                return false;
            }

            return code == other.code;
        }

        public static bool operator ==(ProjectLevel? left, ProjectLevel? right) => left is null ? right is null : left.Equals(right);

        public static bool operator !=(ProjectLevel? left, ProjectLevel? right) => !(left is null ? right is null : left.Equals(right));

        public static readonly ProjectLevel A = new("A");
        public static readonly ProjectLevel B = new("B");
        public static readonly ProjectLevel C = new("C");

        /// <summary>
        /// Максимальная длина поля в базе данных для хранения сериализованного значения
        /// </summary>
        public static readonly int DB_FIELD_MAX_LENGTH = 1;

        private static readonly string[] aVariants = ["a", "A", "а", "А"];
        private static readonly string[] bVariants = ["b", "B", "в", "В"];
        private static readonly string[] cVariants = ["c", "C", "с", "С"];

        public static ProjectLevel Parse(string value)
        {
            if (aVariants.Contains(value))
            {
                return A;
            }
            else if (bVariants.Contains(value))
            {
                return B;
            }
            else if (cVariants.Contains(value))
            {
                return C;
            }
            else
            {
                throw new ArgumentException("Invalid project level code");
            }
        }

        public static bool TryParse(string? value, [NotNullWhen(true)] out ProjectLevel? result)
        {
            if (aVariants.Contains(value))
            {
                result = A;
                return true;
            }
            else if (bVariants.Contains(value))
            {
                result = B;
                return true;
            }
            else if (cVariants.Contains(value))
            {
                result = C;
                return true;
            }
            else
            {
                result = null;
                return false;
            }
        }

        internal class ProjectLevelJsonConverter : StringValueObjectJsonConverter<ProjectLevel>
        {
            public ProjectLevelJsonConverter() : base(Parse, x => x.ToString()) { }
        }
    }
}
