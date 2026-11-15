namespace TeamProject.Domain.ValueObjects.User
{
    /// <summary>
    /// Идентификатор преподавателя из РУНП
    /// </summary>
    [JsonConverter(typeof(TeacherKeyJsonConverter))]
    public sealed class TeacherKey : IEquatable<TeacherKey>
    {
        public TeacherKey(string tkey)
        {
            if (string.IsNullOrEmpty(tkey))
            {
                throw new ArgumentException("Teacher key must be not empty");
            }

            if (tkey.Length != 32)
            {
                throw new ArgumentException("Teacher key must contain 32 characters");
            }

            Value = tkey;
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
            return Equals(obj as TeacherKey);
        }

        public bool Equals(TeacherKey? other)
        {
            if (other is null)
            {
                return false;
            }
            return Value.Equals(other.Value);
        }

        public static bool operator ==(TeacherKey? left, TeacherKey? right) => left is null ? right is null : left.Equals(right);

        public static bool operator !=(TeacherKey? left, TeacherKey? right) => !(left is null ? right is null : left.Equals(right));

        internal class TeacherKeyJsonConverter : StringValueObjectJsonConverter<TeacherKey>
        {
            public TeacherKeyJsonConverter() : base(x => new TeacherKey(x), x => x.Value) { }
        }

        public static bool TryParse(string value, out TeacherKey? result)
        {
            result = null;

            if (string.IsNullOrEmpty(value))
            {
                return false;
            }

            try
            {
                result = new TeacherKey(value);

                return true;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }
    }
}
