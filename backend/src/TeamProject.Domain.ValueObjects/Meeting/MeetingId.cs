namespace TeamProject.Domain.ValueObjects.Meeting
{
    /// <summary>
    /// Идентификатор встречи
    /// </summary>
    [JsonConverter(typeof(MeetingIdJsonConverter))]
    public sealed class MeetingId : IEquatable<MeetingId>
    {
        public MeetingId(Guid value)
        {
            if (value == default)
            {
                throw new ArgumentException("Invalid guid value");
            }

            Value = value;
        }

        public Guid Value { get; }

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
            return Equals(obj as MeetingId);
        }

        public bool Equals(MeetingId? other)
        {
            if (other is null)
            {
                return false;
            }
            return Value == other.Value;
        }

        public static bool operator ==(MeetingId left, MeetingId right) => left.Equals(right);

        public static bool operator !=(MeetingId left, MeetingId right) => !left.Equals(right);

        /// <summary>
        /// Сгенерировать новый идентификатор
        /// </summary>
        public static MeetingId Create()
        {
            return new MeetingId(Guid.NewGuid());
        }

        internal class MeetingIdJsonConverter : GuidValueObjectJsonConverter<MeetingId>
        {
            public MeetingIdJsonConverter() : base(x => new MeetingId(x), x => x.Value) { }
        }

        public static bool TryParse(string value, out MeetingId? result)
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
                result = new MeetingId(id);

                return true;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }
    }
}
