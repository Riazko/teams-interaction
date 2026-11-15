namespace TeamProject.Domain.ValueObjects.Shared
{
    public sealed class DateTimeRange : IEquatable<DateTimeRange>
    {
        public DateTimeRange(DateTime beginning, DateTime ending)
        {
            if (ending < beginning)
            {
                throw new ArgumentException("Beginning must be early than ending");
            }

            Beginning = beginning;
            Ending = ending;
        }

        public DateTime Beginning { get; }
        public DateTime Ending { get; }

        public override string ToString()
        {
            return string.Concat(Beginning.ToString(), " - ", Ending.ToString());
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Beginning.GetHashCode(), Ending.GetHashCode());
        }

        public override bool Equals(object? obj)
        {
            return Equals(obj as DateTimeRange);
        }

        public bool Equals(DateTimeRange? other)
        {
            if (other is null)
            {
                return false;
            }
            return Beginning == other.Beginning && Ending == other.Ending;
        }
    }
}
