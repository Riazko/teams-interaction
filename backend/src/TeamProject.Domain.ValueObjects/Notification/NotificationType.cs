namespace TeamProject.Domain.ValueObjects.Notification
{
    [JsonConverter(typeof(NotificationTypeJsonConverter))]
    public sealed class NotificationType : IEquatable<NotificationType>
    {
        private NotificationType(int id)
        {
            Id = id;
        }

        public int Id { get; }

        public override string ToString()
        {
            return Id.ToString();
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }

        public override bool Equals(object? obj)
        {
            return Equals(obj as NotificationType);
        }

        public bool Equals(NotificationType? other)
        {
            if (other is null)
            {
                return false;
            }

            return Id == other.Id;
        }

        public static bool operator ==(NotificationType left, NotificationType right) => left.Equals(right);

        public static bool operator !=(NotificationType left, NotificationType right) => !left.Equals(right);

        public static NotificationType Create(int value)
        {
            return value switch
            {
                1 => NOTIFICATION_FOR_CURATOR_THAT_NEW_TASKS_ARE_PENDING_CHECKING,
                2 => NOTIFICATION_FOR_CURATOR_THAT_GRADING_PERIOD_BEGAN,
                3 => NOTIFICATION_FOR_CURATOR_THAT_DIDNT_GRADE_STUDENTS,
                4 => NOTIFICATION_FOR_STUDENT_WHO_BECOME_TEAMLEAD,
                5 => NOTIFICATION_FOR_STUDENT_THAT_NEW_ITERATION_WAS_CREATED,
                6 => NOTIFICATION_FOR_STUDENT_ABOUT_NEW_ASSIGNED_TASK,
                7 => NOTIFICATION_FOR_STUDENT_ABOUT_TASK_EXPIRATION_APPROACHING,
                8 => NOTIFICATION_FOR_STUDENT_THAT_GRADING_PERIOD_BEGAN,
                9 => NOTIFICATION_FOR_STUDENT_THAT_DIDNT_GRADE_OTHERS,
                _ => throw new ArgumentException("Unknown notification type id"),
            };
        }

        internal class NotificationTypeJsonConverter : IntValueObjectJsonConverter<NotificationType>
        {
            public NotificationTypeJsonConverter() : base(x => new NotificationType(x), x => x.Id) { }
        }

        /// <summary>
        /// 1: В итерации выложены задачи на проверку (для куратора)
        /// </summary>
        public static readonly NotificationType NOTIFICATION_FOR_CURATOR_THAT_NEW_TASKS_ARE_PENDING_CHECKING = new(1);

        /// <summary>
        /// 2: Начало периода оценки текущей итерации (для куратора)
        /// </summary>
        public static readonly NotificationType NOTIFICATION_FOR_CURATOR_THAT_GRADING_PERIOD_BEGAN = new(2);

        /// <summary>
        /// 3: Крайний срок оценки итерации (для куратора)
        /// </summary>
        public static readonly NotificationType NOTIFICATION_FOR_CURATOR_THAT_DIDNT_GRADE_STUDENTS = new(3);

        /// <summary>
        /// 4: Студент назначен руководителем проекта (для студента)
        /// </summary>
        public static readonly NotificationType NOTIFICATION_FOR_STUDENT_WHO_BECOME_TEAMLEAD = new(4);

        /// <summary>
        /// 5: Создана итерация (для студента)
        /// </summary>
        public static readonly NotificationType NOTIFICATION_FOR_STUDENT_THAT_NEW_ITERATION_WAS_CREATED = new(5);

        /// <summary>
        /// 6: На студента назначена задача (для студента)
        /// </summary>
        public static readonly NotificationType NOTIFICATION_FOR_STUDENT_ABOUT_NEW_ASSIGNED_TASK = new(6);

        /// <summary>
        /// 7: Срок исполнения задачи истекает (для студента)
        /// </summary>
        public static readonly NotificationType NOTIFICATION_FOR_STUDENT_ABOUT_TASK_EXPIRATION_APPROACHING = new(7);

        /// <summary>
        /// 8: Начало периода оценки итерации (для студента)
        /// </summary>
        public static readonly NotificationType NOTIFICATION_FOR_STUDENT_THAT_GRADING_PERIOD_BEGAN = new(8);

        /// <summary>
        /// 9: Крайний срок оценки за итерацию (для студента)
        /// </summary>
        public static readonly NotificationType NOTIFICATION_FOR_STUDENT_THAT_DIDNT_GRADE_OTHERS = new(9);
    }
}
