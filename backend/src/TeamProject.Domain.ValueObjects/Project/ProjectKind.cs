namespace TeamProject.Domain.ValueObjects.Project
{
    /// <summary>
    /// Тип проекта: монопрограммный, межпрограммный, ядерный
    /// </summary>
    [JsonConverter(typeof(ProjectKindJsonConverter))]
    public sealed class ProjectKind : IEquatable<ProjectKind>
    {
        private const string CODE_MONOPROGRAM = "MONOPROGRAM";
        private const string CODE_INTERPROGRAM = "INTERPROGRAM";
        private const string CODE_CORE = "CORE";

        private readonly string code;

        private ProjectKind(string code)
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
            return Equals(obj as ProjectKind);
        }

        public bool Equals(ProjectKind? other)
        {
            if (other is null)
            {
                return false;
            }

            return code == other.code;
        }

        public static bool operator ==(ProjectKind left, ProjectKind right) => left.Equals(right);

        public static bool operator !=(ProjectKind left, ProjectKind right) => !left.Equals(right);

        /// <summary>
        /// Монопрограммный
        /// </summary>
        public static readonly ProjectKind MONOPROGRAM = new(CODE_MONOPROGRAM);

        /// <summary>
        /// Межпрограммный
        /// </summary>
        public static readonly ProjectKind INTERPROGRAM = new(CODE_INTERPROGRAM);

        /// <summary>
        /// Ядерный
        /// </summary>
        public static readonly ProjectKind CORE = new(CODE_CORE);

        public static ProjectKind Parse(string value)
        {
            return value switch
            {
                CODE_MONOPROGRAM => MONOPROGRAM,
                CODE_INTERPROGRAM => INTERPROGRAM,
                CODE_CORE => CORE,
                _ => throw new ArgumentException("Unknown project kind"),
            };
        }

        /// <summary>
        /// Создание объекта на основе данных из БД
        /// </summary>
        public static ProjectKind Create(bool isMultiprogram, bool isKernel)
        {
            if (isMultiprogram)
            {
                return isKernel ? CORE : INTERPROGRAM;
            }
            else
            {
                return MONOPROGRAM;
            }
        }

        internal class ProjectKindJsonConverter : StringValueObjectJsonConverter<ProjectKind>
        {
            public ProjectKindJsonConverter() : base(Parse, x => x.ToString()) { }
        }
    }
}
