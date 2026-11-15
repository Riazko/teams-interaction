using System.Text.RegularExpressions;

namespace TeamProject.Domain.ValueObjects.Student
{
    /// <summary>
    /// Идентификатор студента (из UNI)
    /// </summary>
    [JsonConverter(typeof(StudentIdJsonConverter))]
    public sealed class StudentId : IEquatable<StudentId>
    {
        private readonly static Regex regex = new(@"^studen[a-zA-Z0-9]{26}$", RegexOptions.Compiled | RegexOptions.IgnoreCase);

        public StudentId(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new ArgumentException("Student ID must be non-empty", nameof(value));
            }

            if (value.Length != 32)
            {
                throw new ArgumentException("Student ID must contain 32 characters");
            }

            if (!regex.IsMatch(value))
            {
                throw new ArgumentException("Invalid format of Student ID");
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
            return Equals(obj as StudentId);
        }

        public bool Equals(StudentId? other)
        {
            if (other is null)
            {
                return false;
            }
            return Value == other.Value;
        }

        public static bool operator ==(StudentId? left, StudentId? right) => left is null ? right is null : left.Equals(right);

        public static bool operator !=(StudentId? left, StudentId? right) => !(left is null ? right is null : left.Equals(right));

        internal class StudentIdJsonConverter : StringValueObjectJsonConverter<StudentId>
        {
            public StudentIdJsonConverter() : base(x => new StudentId(x), x => x.Value) { }
        }

        public static bool TryParse(string value, out StudentId? result)
        {
            result = null;

            if (string.IsNullOrEmpty(value))
            {
                return false;
            }

            try
            {
                result = new StudentId(value);

                return true;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }
    }
}
