namespace TeamProject.Domain.ValueObjects.Organization
{
    [JsonConverter(typeof(InnJsonConverter))]
    public class INN : IEquatable<INN>
    {
        public const int MAX_LENGTH = 15;

        public INN(string value)
        {
            if (MAX_LENGTH < value.Length)
            {
                throw new ArgumentException("INN length exceeded");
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
            return Equals(obj as INN);
        }

        public bool Equals(INN? other)
        {
            if (other is null)
            {
                return false;
            }
            return Value == other.Value;
        }

        public static bool operator ==(INN? left, INN? right) => left is null ? right is null : left.Equals(right);

        public static bool operator !=(INN? left, INN? right) => !(left is null ? right is null : left.Equals(right));

        internal class InnJsonConverter : StringValueObjectJsonConverter<INN>
        {
            public InnJsonConverter() : base(x => new INN(x), x => x.Value) { }
        }
    }
}
