namespace TeamProject.Domain.ValueObjects.User
{
    /// <summary>
    /// Идентификатор пользователя
    /// </summary>
    [JsonConverter(typeof(UserGuidJsonConverter))]
    public sealed class UserGuid(Guid value) : IEquatable<UserGuid>
    {
        public Guid Value { get; } = value;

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
            return Equals(obj as UserGuid);
        }

        public bool Equals(UserGuid? other)
        {
            if (other is null)
            {
                return false;
            }
            return Value == other.Value;
        }

        public static bool operator ==(UserGuid? left, UserGuid? right) => left is null ? right is null : left.Equals(right);

        public static bool operator !=(UserGuid? left, UserGuid? right) => !(left is null ? right is null : left.Equals(right));

        internal class UserGuidJsonConverter : GuidValueObjectJsonConverter<UserGuid>
        {
            public UserGuidJsonConverter() : base(x => new UserGuid(x), x => x.Value) { }
        }

        public static bool TryParse(string value, out UserGuid? result)
        {
            result = null;

            if (string.IsNullOrEmpty(value))
            {
                return false;
            }

            if (!Guid.TryParse(value, out var id))
            {
                return false;
            }

            try
            {
                result = new UserGuid(id);

                return true;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }
    }
}
