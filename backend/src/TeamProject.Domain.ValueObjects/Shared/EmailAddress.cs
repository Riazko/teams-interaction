using System.ComponentModel.DataAnnotations;

namespace TeamProject.Domain.ValueObjects.Shared
{
    /// <summary>
    /// Адрес электронной почты
    /// </summary>
    [JsonConverter(typeof(EmailAddressJsonConverter))]
    public sealed class EmailAddress : IEquatable<EmailAddress>
    {
        private static readonly EmailAddressAttribute attribute = new();

        public static EmailAddress From(string value, bool validate = true) => new(value, validate);

        public EmailAddress(string value, bool validate = true)
        {
            if (validate && string.IsNullOrEmpty(value))
            {
                throw new ArgumentException("Email пользователя не может быть пустой строкой");
            }

            if (validate && !attribute.IsValid(value))
            {
                throw new ArgumentException("Email пользователя имеет неправильный формат");
            }

            Value = value;
        }

        public string Value { get; }

        public override string ToString()
        {
            return Value;
        }

        public override int GetHashCode()
        {
            return Value.GetHashCode();
        }

        public override bool Equals(object? obj)
        {
            return Equals(obj as EmailAddress);
        }

        public bool Equals(EmailAddress? other)
        {
            if (other is null)
            {
                return false;
            }

            return Value == other.Value;
        }

        public static bool operator ==(EmailAddress? left, EmailAddress? right) => left is null ? right is null : left.Equals(right);

        public static bool operator !=(EmailAddress? left, EmailAddress? right) => !(left is null ? right is null : left.Equals(right));

        internal class EmailAddressJsonConverter : StringValueObjectJsonConverter<EmailAddress>
        {
            public EmailAddressJsonConverter() : base(x => From(x, false), x => x.Value) { }
        }
    }
}