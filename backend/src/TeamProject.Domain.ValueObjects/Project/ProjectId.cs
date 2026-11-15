namespace TeamProject.Domain.ValueObjects.Project
{
    /// <summary>
    /// Идентификатор проекта
    /// </summary>
    [JsonConverter(typeof(ProjectIdJsonConverter))]
    public sealed class ProjectId : IEquatable<ProjectId>
    {
        /// <summary>
        /// После перехода с ЛКР на ЛКП в качестве источника данных о проектах, для проектов из ЛКП был добавлен сдвиг идентификаторов.
        /// Идентификаторы новых проектов стали начинаться с 10001.
        /// </summary>
        public const int MAX_LEGACY_PROJECT_ID = 10000;

        public ProjectId(int value)
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value));
            }

            Value = value;
        }

        public int Value { get; }

        /// <summary>
        /// Признак проекта из устаревшей ИС "ЛК Работодателя"
        /// </summary>
        public bool IsLegacyProject
        {
            get => Value <= MAX_LEGACY_PROJECT_ID;
        }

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
            return Equals(obj as ProjectId);
        }

        public bool Equals(ProjectId? other)
        {
            if (other is null)
            {
                return false;
            }
            return Value == other.Value;
        }

        public static bool operator ==(ProjectId? left, ProjectId? right) => left is null ? right is null : left.Equals(right);

        public static bool operator !=(ProjectId? left, ProjectId? right) => !(left is null ? right is null : left.Equals(right));

        internal class ProjectIdJsonConverter : IntValueObjectJsonConverter<ProjectId>
        {
            public ProjectIdJsonConverter() : base(x => new ProjectId(x), x => x.Value) { }
        }

        public static bool TryParse(string value, out ProjectId? result)
        {
            result = null;

            if (string.IsNullOrEmpty(value))
            {
                return false;
            }

            if (!int.TryParse(value, out var id))
            {
                return false;
            }

            try
            {
                result = new ProjectId(id);

                return true;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }
    }
}
