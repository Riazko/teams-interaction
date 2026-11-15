namespace TeamProject.Domain.ValueObjects.ProjectInstance
{
    /// <summary>
    /// Идентификатор экземпляра проекта
    /// </summary>
    [JsonConverter(typeof(InstanceIdJsonConverter))]
    public sealed class InstanceId : IEquatable<InstanceId>
    {
        public InstanceId()
        {
            Value = Guid.NewGuid();
        }

        public InstanceId(Guid value)
        {
            if (value == default)
            {
                throw new ArgumentException(null, nameof(value));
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
            return Equals(obj as InstanceId);
        }

        public bool Equals(InstanceId? other)
        {
            if (other is null)
            {
                return false;
            }

            return Value == other.Value;
        }

        public static bool operator ==(InstanceId? left, InstanceId? right) => left is null ? right is null : left.Equals(right);

        public static bool operator !=(InstanceId? left, InstanceId? right) => !(left is null ? right is null : left.Equals(right));

        internal class InstanceIdJsonConverter : GuidValueObjectJsonConverter<InstanceId>
        {
            public InstanceIdJsonConverter() : base(x => new InstanceId(x), x => x.Value) { }
        }

        public static bool TryParse(string value, out InstanceId? result)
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
                result = new InstanceId(id);

                return true;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }
    }
}
