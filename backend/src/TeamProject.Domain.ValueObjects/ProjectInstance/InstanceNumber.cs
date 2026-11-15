namespace TeamProject.Domain.ValueObjects.ProjectInstance
{
    /// <summary>
    /// Номер экземпляра проекта
    /// </summary>
    [JsonConverter(typeof(InstanceNumberJsonConverter))]
    public sealed class InstanceNumber : IEquatable<InstanceNumber>
    {
        public InstanceNumber(int value)
        {
            if (value <= 0)
            {
                throw new ArgumentException("Instance number must be greater than zero");
            }

            Value = value;
        }

        public int Value { get; }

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
            return Equals(obj as InstanceNumber);
        }

        public bool Equals(InstanceNumber? other)
        {
            if (other is null)
            {
                return false;
            }
            return Value == other.Value;
        }

        public static bool operator ==(InstanceNumber left, InstanceNumber right) => left.Equals(right);

        public static bool operator !=(InstanceNumber left, InstanceNumber right) => !left.Equals(right);

        internal class InstanceNumberJsonConverter : IntValueObjectJsonConverter<InstanceNumber>
        {
            public InstanceNumberJsonConverter() : base(x => new InstanceNumber(x), x => x.Value) { }
        }

        public static bool TryParse(string value, out InstanceNumber? result)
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
                result = new InstanceNumber(id);

                return true;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }
    }
}
