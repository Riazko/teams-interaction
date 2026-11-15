namespace TeamProject.Domain.ValueObjects.Shared
{
    public sealed class TimeRange : IEquatable<TimeRange>
    {
        public TimeRange(TimeOnly beginning, TimeOnly ending)
        {
            if (ending < beginning)
            {
                throw new ArgumentException("Beginning must be early than ending");
            }

            Beginning = beginning;
            Ending = ending;
        }

        public TimeOnly Beginning { get; }
        public TimeOnly Ending { get; }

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
            return Equals(obj as DateRange);
        }

        public bool Equals(TimeRange? other)
        {
            if (other is null)
            {
                return false;
            }
            return Beginning == other.Beginning && Ending == other.Ending;
        }
    }
}
