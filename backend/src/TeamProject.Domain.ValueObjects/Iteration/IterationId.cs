namespace TeamProject.Domain.ValueObjects.Iteration
{
    [JsonConverter(typeof(IterationIdJsonConverter))]
    public sealed class IterationId(int value) : IEquatable<IterationId>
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
            return Equals(obj as IterationId);
        }

        public bool Equals(IterationId? other)
        {
            if (other is null)
            {
                return false;
            }
            return Value == other.Value;
        }

        public static bool operator ==(IterationId? left, IterationId? right) => left is null ? right is null : left.Equals(right);

        public static bool operator !=(IterationId? left, IterationId? right) => !(left is null ? right is null : left.Equals(right));

        internal class IterationIdJsonConverter : IntValueObjectJsonConverter<IterationId>
        {
            public IterationIdJsonConverter() : base(x => new IterationId(x), x => x.Value) { }
        }

        public static bool TryParse(string value, out IterationId? result)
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
                result = new IterationId(id);

                return true;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }
    }
}
