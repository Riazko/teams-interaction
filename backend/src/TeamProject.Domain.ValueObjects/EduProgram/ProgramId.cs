namespace TeamProject.Domain.ValueObjects.EduProgram
{
    /// <summary>
    /// Идентификатор образовательной программы (из УПОП)
    /// </summary>
    [JsonConverter(typeof(ProgramIdJsonConverter))]
    public sealed class ProgramId(int value) : IEquatable<ProgramId>
    {
        public int Value { get; } = value;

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
            return Equals(obj as ProgramId);
        }

        public bool Equals(ProgramId? other)
        {
            if (other is null)
            {
                return false;
            }

            return Value == other.Value;
        }

        public static bool operator ==(ProgramId left, ProgramId right) => left.Equals(right);

        public static bool operator !=(ProgramId left, ProgramId right) => !left.Equals(right);

        internal class ProgramIdJsonConverter : IntValueObjectJsonConverter<ProgramId>
        {
            public ProgramIdJsonConverter() : base(x => new ProgramId(x), x => x.Value) { }
        }

        public static bool TryParse(string value, out ProgramId? result)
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
                result = new ProgramId(id);

                return true;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }
    }
}
