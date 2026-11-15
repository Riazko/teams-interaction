namespace TeamProject.Domain.ValueObjects.Participant
{
    [JsonConverter(typeof(ParticipantIdJsonConverter))]
    public sealed class ParticipantId(int value) : IEquatable<ParticipantId>
    {
        public int Value { get; } = value;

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
            return Equals(obj as ParticipantId);
        }

        public bool Equals(ParticipantId? other)
        {
            if (other is null)
            {
                return false;
            }
            return Value == other.Value;
        }

        public static bool operator ==(ParticipantId? left, ParticipantId? right) => left is null ? right is null : left.Equals(right);

        public static bool operator !=(ParticipantId? left, ParticipantId? right) => !(left is null ? right is null : left.Equals(right));

        internal class ParticipantIdJsonConverter : IntValueObjectJsonConverter<ParticipantId>
        {
            public ParticipantIdJsonConverter() : base(x => new ParticipantId(x), x => x.Value) { }
        }

        public static bool TryParse(string value, out ParticipantId? result)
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
                result = new ParticipantId(id);

                return true;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }
    }
}
