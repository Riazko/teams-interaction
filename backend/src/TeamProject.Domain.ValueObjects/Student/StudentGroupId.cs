using System.Text.RegularExpressions;

namespace TeamProject.Domain.ValueObjects.Student
{
    /// <summary>
    /// Идентификатор студенческой группы
    /// </summary>
    [JsonConverter(typeof(StudentGroupIdIdJsonConverter))]
    public sealed class StudentGroupId : IEquatable<StudentGroupId>
    {
        private readonly static Regex regex = new(@"^undigr[a-zA-Z0-9]{26}$", RegexOptions.Compiled | RegexOptions.IgnoreCase);

        public StudentGroupId(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new ArgumentException("Group ID must be non-empty", nameof(value));
            }

            if (value.Length != 32)
            {
                throw new ArgumentException("Group ID must contain 32 characters");
            }

            if (!regex.IsMatch(value))
            {
                throw new ArgumentException("Invalid format of Group ID");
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
            return Equals(obj as StudentGroupId);
        }

        public bool Equals(StudentGroupId? other)
        {
            if (other is null)
            {
                return false;
            }
            return Value == other.Value;
        }

        public static bool operator ==(StudentGroupId? left, StudentGroupId? right) => left is null ? right is null : left.Equals(right);

        public static bool operator !=(StudentGroupId? left, StudentGroupId? right) => !(left is null ? right is null : left.Equals(right));

        internal class StudentGroupIdIdJsonConverter : StringValueObjectJsonConverter<StudentGroupId>
        {
            public StudentGroupIdIdJsonConverter() : base(x => new StudentGroupId(x), x => x.Value) { }
        }

        public static bool TryParse(string value, out StudentGroupId? result)
        {
            result = null;

            if (string.IsNullOrEmpty(value))
            {
                return false;
            }

            try
            {
                result = new StudentGroupId(value);

                return true;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }
    }
}
