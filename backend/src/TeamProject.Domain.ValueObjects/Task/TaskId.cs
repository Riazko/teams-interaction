namespace TeamProject.Domain.ValueObjects.Task
{
    [JsonConverter(typeof(TaskIdJsonConverter))]
    public sealed class TaskId(int value) : IEquatable<TaskId>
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
            return Equals(obj as TaskId);
        }

        public bool Equals(TaskId? other)
        {
            if (other is null)
            {
                return false;
            }
            return Value == other.Value;
        }

        public static bool operator ==(TaskId? left, TaskId? right) => left is null ? right is null : left.Equals(right);

        public static bool operator !=(TaskId? left, TaskId? right) => !(left is null ? right is null : left.Equals(right));

        internal class TaskIdJsonConverter : IntValueObjectJsonConverter<TaskId>
        {
            public TaskIdJsonConverter() : base(x => new TaskId(x), x => x.Value) { }
        }

        public static bool TryParse(string value, out TaskId? result)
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
                result = new TaskId(id);

                return true;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }
    }
}
