namespace TeamProject.Domain.ValueObjects.Project
{
    /// <summary>
    /// Идентификатор образовательной программы в рамках проекта
    /// </summary>
    [JsonConverter(typeof(ThematicGroupIdJsonConverter))]
    public sealed class ThematicGroupId : IEquatable<ThematicGroupId>
    {
        public ThematicGroupId(int value)
        {
            Value = value;
        }

        public int Value { get; }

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
            return Equals(obj as ThematicGroupId);
        }

        public bool Equals(ThematicGroupId? other)
        {
            if (other is null)
            {
                return false;
            }

            return Value == other.Value;
        }

        public static bool operator ==(ThematicGroupId? left, ThematicGroupId? right) => left is null ? right is null : left.Equals(right);

        public static bool operator !=(ThematicGroupId? left, ThematicGroupId? right) => !(left is null ? right is null : left.Equals(right));

        internal class ThematicGroupIdJsonConverter : IntValueObjectJsonConverter<ThematicGroupId>
        {
            public ThematicGroupIdJsonConverter() : base(x => new ThematicGroupId(x), x => x.Value) { }
        }

        public static bool TryParse(string value, out ThematicGroupId? result)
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
                result = new ThematicGroupId(id);

                return true;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }
    }
}
