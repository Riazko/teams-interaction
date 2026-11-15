namespace TeamProject.Domain.ValueObjects.Subgroup
{
    [JsonConverter(typeof(SubgroupIdJsonConverter))]
    public sealed class SubgroupId : IEquatable<SubgroupId>
    {
        public SubgroupId(int value)
        {
            if (value <= 0)
            {
                throw new ArgumentException("Invalid subgroup ID");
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
            return Equals(obj as SubgroupId);
        }

        public bool Equals(SubgroupId? other)
        {
            if (other is null)
            {
                return false;
            }
            return Value == other.Value;
        }

        public static bool operator ==(SubgroupId left, SubgroupId right) => left.Equals(right);

        public static bool operator !=(SubgroupId left, SubgroupId right) => !left.Equals(right);

        internal class SubgroupIdJsonConverter : IntValueObjectJsonConverter<SubgroupId>
        {
            public SubgroupIdJsonConverter() : base(x => new SubgroupId(x), x => x.Value) { }
        }

        public static bool TryParse(string value, out SubgroupId? result)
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
                result = new SubgroupId(id);

                return true;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }
    }
}
