namespace TeamProject.Domain.ValueObjects.Task
{
    /// <summary>
    /// Состояние задачи
    /// </summary>
    [JsonConverter(typeof(TaskStateJsonConverter))]
    public sealed class TaskState : IEquatable<TaskState>
    {
        private readonly int value;

        private TaskState(int value)
        {
            this.value = value;
        }

        /// <summary>
        /// Получить значение для хранения в базе данных
        /// </summary>
        public int GetValue()
        {
            return value;
        }

        public override string ToString()
        {
            return value.ToString();
        }

        public override int GetHashCode()
        {
            return value.GetHashCode();
        }

        public override bool Equals(object? obj)
        {
            return Equals(obj as TaskState);
        }

        public bool Equals(TaskState? other)
        {
            if (other is null)
            {
                return false;
            }

            return value == other.value;
        }

        public static bool operator ==(TaskState? left, TaskState? right) => left is null ? right is null : left.Equals(right);

        public static bool operator !=(TaskState? left, TaskState? right) => !(left is null ? right is null : left.Equals(right));

        /// <summary>
        /// Задача в процессе выполнения
        /// </summary>
        public static readonly TaskState IN_PROGRESS = new(1);

        /// <summary>
        /// задача на проверке
        /// </summary>
        public static readonly TaskState ON_CHECKING = new(2);

        /// <summary>
        /// Задача выполнена
        /// </summary>
        public static readonly TaskState COMPLETED = new(3);


        public static TaskState Parse(int value)
        {
            return value switch
            {
                1 => IN_PROGRESS,
                2 => ON_CHECKING,
                3 => COMPLETED,
                _ => throw new ArgumentException("Invalid task state identifier"),
            };
        }


        internal class TaskStateJsonConverter : IntValueObjectJsonConverter<TaskState>
        {
            public TaskStateJsonConverter() : base(x => new TaskState(x), x => x.GetValue()) { }
        }
    }
}
