namespace TeamProject.Domain.ValueObjects.Organization
{
    [JsonConverter(typeof(OrganizationNameJsonConverter))]
    public class OrganizationName(string value) : IEquatable<OrganizationName>
    {
        public string Value { get; } = value;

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
            return Equals(obj as OrganizationName);
        }

        public bool Equals(OrganizationName? other)
        {
            if (other is null)
            {
                return false;
            }
            return Value == other.Value;
        }

        public static bool operator ==(OrganizationName? left, OrganizationName? right) => left is null ? right is null : left.Equals(right);

        public static bool operator !=(OrganizationName? left, OrganizationName? right) => !(left is null ? right is null : left.Equals(right));

        public static implicit operator OrganizationName(string value) => new(value);

        public static implicit operator string(OrganizationName obj) => obj.Value;

        public const string URFU_NAME = "ФГАОУ ВО «УрФУ имени первого Президента России Б.Н. Ельцина»";
        public const string URFU_LOGO = "https://urfu.ru/typo3conf/ext/urfu/Resources/Public/images/header/logo1.png";

        public static OrganizationName URFU { get; } = new(URFU_NAME);

        public bool IsURFU => Value.Equals(URFU_NAME);

        internal class OrganizationNameJsonConverter : StringValueObjectJsonConverter<OrganizationName>
        {
            public OrganizationNameJsonConverter() : base(x => new OrganizationName(x), x => x.Value) { }
        }
    }
}
