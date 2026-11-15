namespace TeamProject.Domain.ValueObjects.Organization
{
    [JsonConverter(typeof(OrganizationIdJsonConverter))]
    public sealed class OrganizationId : IEquatable<OrganizationId>
    {
        public OrganizationId(Guid value)
        {
            if (value == default)
            {
                throw new ArgumentException("Invalid guid value");
            }

            Value = value;
        }

        public Guid Value { get; }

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
            return Equals(obj as OrganizationId);
        }

        public bool Equals(OrganizationId? other)
        {
            if (other is null)
            {
                return false;
            }
            return Value == other.Value;
        }

        public static bool operator ==(OrganizationId? left, OrganizationId? right) => left is null ? right is null : left.Equals(right);

        public static bool operator !=(OrganizationId? left, OrganizationId? right) => !(left is null ? right is null : left.Equals(right));

        internal class OrganizationIdJsonConverter : GuidValueObjectJsonConverter<OrganizationId>
        {
            public OrganizationIdJsonConverter() : base(x => new OrganizationId(x), x => x.Value) { }
        }
    }
}
