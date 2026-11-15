using System.Text.RegularExpressions;

namespace TeamProject.Domain.ValueObjects.Shared
{
    /// <summary>
    /// Номер телефона
    /// </summary>
    /// <summary>
    /// Номер телефона
    /// </summary>
    [JsonConverter(typeof(PhoneNumberJsonConverter))]
    public sealed class PhoneNumber : IEquatable<PhoneNumber>
    {
        public static PhoneNumber From(string value, bool validate = true) => new(value, validate);

        public PhoneNumber(string value, bool validate = true)
        {
            if (validate && string.IsNullOrEmpty(value))
            {
                throw new ArgumentException("Номер телефона не может быть пустой строкой");
            }

            if (validate && !PhoneNumberValidator.ValidatePhoneNumber(value))
            {
                throw new ArgumentException("Номер телефона должен состоять только из цифр (мах количество символов - 21). Допускаются пробелы, дефис, круглые скобки");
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
            return Equals(obj as PhoneNumber);
        }

        public bool Equals(PhoneNumber? other)
        {
            if (other is null)
            {
                return false;
            }

            return Value == other.Value;
        }

        public static bool operator ==(PhoneNumber? left, PhoneNumber? right) => left is null ? right is null : left.Equals(right);

        public static bool operator !=(PhoneNumber? left, PhoneNumber? right) => !(left is null ? right is null : left.Equals(right));

        internal class PhoneNumberJsonConverter : StringValueObjectJsonConverter<PhoneNumber>
        {
            public PhoneNumberJsonConverter() : base(x => From(x, false), x => x.Value) { }
        }
    }

    internal partial class PhoneNumberValidator
    {
        public static bool ValidatePhoneNumber(string phoneNumber)
        {
            return PhoneNumberRegex().IsMatch(phoneNumber);
        }

        [GeneratedRegex(@"^\+?[0-9\-\s\(\)]{10,21}$")]
        private static partial Regex PhoneNumberRegex();
    }
}
