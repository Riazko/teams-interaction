namespace TeamProject.Domain.ValueObjects.Shared
{
    public sealed class DateRange : IEquatable<DateRange>
    {
        public DateRange(DateOnly beginning, DateOnly ending)
        {
            if (ending < beginning)
            {
                throw new ArgumentException("Beginning must be early than ending");
            }

            Beginning = beginning;
            Ending = ending;
        }

        public DateOnly Beginning { get; }
        public DateOnly Ending { get; }

        /// <summary>
        /// Проверка текущей даты на вхождение в период
        /// </summary>
        public bool IsTodayInRange()
        {
            return IsInRange(DateOnly.FromDateTime(DateTime.Now));
        }

        /// <summary>
        /// Проверка даты на вхождение в период
        /// </summary>
        public bool IsInRange(DateOnly date)
        {
            return Beginning <= date && date <= Ending;
        }

        /// <summary>
        /// Проверка периода на то, что он завершился раньше заданной даты
        /// </summary>
        public bool IsBefore(DateOnly date)
        {
            return Ending < date;
        }

        /// <summary>
        /// Проверка периода на то, что он начнется позже заданной даты
        /// </summary>
        public bool IsAfter(DateOnly date)
        {
            return date < Beginning;
        }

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

        public bool Equals(DateRange? other)
        {
            if (other is null)
            {
                return false;
            }
            return Beginning == other.Beginning && Ending == other.Ending;
        }

        public static bool operator ==(DateRange left, DateRange right) => left.Equals(right);

        public static bool operator !=(DateRange left, DateRange right) => !left.Equals(right);
    }
}
