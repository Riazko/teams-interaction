namespace TeamProject.Domain.ValueObjects.EduProgram
{
    [JsonConverter(typeof(ProgramUuidJsonConverter))]
    public sealed class ProgramUuid : IEquatable<ProgramUuid>
    {
        public ProgramUuid(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new ArgumentException("Program UUID must be non-empty");
            }

            if (value.Length != 32)
            {
                throw new ArgumentException("Program UUID has invalid value");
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
            return Equals(obj as ProgramUuid);
        }

        public bool Equals(ProgramUuid? other)
        {
            if (other is null)
            {
                return false;
            }

            return Value == other.Value;
        }

        public static bool operator ==(ProgramUuid left, ProgramUuid right) => left.Equals(right);

        public static bool operator !=(ProgramUuid left, ProgramUuid right) => !left.Equals(right);

        internal class ProgramUuidJsonConverter : StringValueObjectJsonConverter<ProgramUuid>
        {
            public ProgramUuidJsonConverter() : base(x => new ProgramUuid(x), x => x.Value) { }
        }

        public static bool TryParse(string value, out ProgramUuid? result)
        {
            result = null;

            if (string.IsNullOrEmpty(value))
            {
                return false;
            }

            try
            {
                result = new ProgramUuid(value);

                return true;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }
    }
}
