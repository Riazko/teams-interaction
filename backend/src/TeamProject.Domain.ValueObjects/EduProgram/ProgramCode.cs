namespace TeamProject.Domain.ValueObjects.EduProgram
{
    [JsonConverter(typeof(ProgramCodeJsonConverter))]
    public sealed class ProgramCode : IEquatable<ProgramCode>
    {
        public static readonly int DB_FIELD_MAX_LENGTH = 20;

        public ProgramCode(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new ArgumentException("Program code must be non-empty");
            }

            if (DB_FIELD_MAX_LENGTH < value.Length)
            {
                throw new ArgumentException("Program code is too long");
            }

            Value = value;
        }

        public string Value { get; }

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
            return Equals(obj as ProgramCode);
        }

        public bool Equals(ProgramCode? other)
        {
            if (other is null)
            {
                return false;
            }

            return Value == other.Value;
        }

        public static bool operator ==(ProgramCode? left, ProgramCode? right) => left is null ? right is null : left.Equals(right);

        public static bool operator !=(ProgramCode? left, ProgramCode? right) => !(left is null ? right is null : left.Equals(right));

        internal class ProgramCodeJsonConverter : StringValueObjectJsonConverter<ProgramCode>
        {
            public ProgramCodeJsonConverter() : base(x => new ProgramCode(x), x => x.Value) { }
        }

        public static bool TryParse(string value, out ProgramCode? result)
        {
            result = null;

            if (string.IsNullOrEmpty(value))
            {
                return false;
            }

            try
            {
                result = new ProgramCode(value);

                return true;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }
    }
}
