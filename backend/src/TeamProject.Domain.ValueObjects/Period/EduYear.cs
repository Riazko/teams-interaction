namespace TeamProject.Domain.ValueObjects.Period
{
    /// <summary>
    /// Учебный год
    /// </summary>
    [JsonConverter(typeof(EduYearJsonConverter))]
    public sealed class EduYear : IEquatable<EduYear>
    {
        private readonly int value;

        public EduYear(int value)
        {
            if (value < 2000)
            {
                throw new ArgumentException("Educational year must be greater than 2000", nameof(value));
            }

            var maxYear = DateTime.Now.Year + 1;

            if (maxYear < value)
            {
                throw new ArgumentException(string.Format("Educational year must be less than {0}", maxYear), nameof(value));
            }

            this.value = value;
        }

        public int GetValue()
        {
            return value;
        }

        public override string ToString()
        {
            return string.Format("{0}/{1}", value, value + 1);
        }

        public override int GetHashCode()
        {
            return value.GetHashCode();
        }

        public override bool Equals(object? obj)
        {
            return Equals(obj as EduYear);
        }

        public bool Equals(EduYear? other)
        {
            if (other is null)
            {
                return false;
            }

            return value == other.value;
        }

        public static bool operator ==(EduYear? left, EduYear? right) => left is null ? right is null : left.Equals(right);

        public static bool operator !=(EduYear? left, EduYear? right) => !(left is null ? right is null : left.Equals(right));

        internal class EduYearJsonConverter : IntValueObjectJsonConverter<EduYear>
        {
            public EduYearJsonConverter() : base(x => new EduYear(x), x => x.GetValue()) { }
        }

        public static bool TryParse(string value, out EduYear? result)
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
                result = new EduYear(id);

                return true;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }
    }
}
