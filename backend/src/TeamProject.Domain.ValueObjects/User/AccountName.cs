namespace TeamProject.Domain.ValueObjects.User
{
    /// <summary>
    /// Идентификатор пользователя из SSO (в нижнем регистре)
    /// </summary>
    [JsonConverter(typeof(AccountNameJsonConverter))]
    public sealed class AccountName : IEquatable<AccountName>
    {
        public AccountName(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new ArgumentException("Username must be a non-empty string");
            }

            if (MAX_LENGTH < value.Length)
            {
                throw new ArgumentException("Username is too long");
            }

            Value = value.ToLower();
        }

        /// <summary>
        /// Логин пользователя в нижнем регистре
        /// </summary>
        public string Value { get; }

        public const int MAX_LENGTH = 250;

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
            return Equals(obj as AccountName);
        }

        public bool Equals(AccountName? other)
        {
            if (other is null)
            {
                return false;
            }
            return Value == other.Value;
        }

        public static bool operator ==(AccountName? left, AccountName? right) => left is null ? right is null : left.Equals(right);

        public static bool operator !=(AccountName? left, AccountName? right) => !(left is null ? right is null : left.Equals(right));

        internal class AccountNameJsonConverter : StringValueObjectJsonConverter<AccountName>
        {
            public AccountNameJsonConverter() : base(x => new AccountName(x), x => x.Value) { }
        }

        public static bool TryParse(string value, out AccountName? result)
        {
            result = null;

            if (string.IsNullOrEmpty(value))
            {
                return false;
            }

            try
            {
                result = new AccountName(value);

                return true;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }
    }
}
