namespace TeamProject.App.DTO.Outgoing.Timeline
{
    public sealed class TimelineEventType : IEquatable<TimelineEventType>
    {
        private TimelineEventType(string value)
        {
            Code = value;
        }

        public string Code { get; }

        public static readonly TimelineEventType PARTICIPANT_CREATED = new("PARTICIPANT_CREATED");

        public static readonly TimelineEventType DOCUMENT_CREATED = new("DOCUMENT_CREATED");

        public static readonly TimelineEventType DISCUSSION_CREATED = new("DISCUSSION_CREATED");

        public static readonly TimelineEventType TASK_CREATED = new("TASK_CREATED");


        public override string ToString()
        {
            return Code.ToString();
        }

        public override int GetHashCode()
        {
            return Code.GetHashCode();
        }

        public override bool Equals(object? obj)
        {
            return Equals(obj as TimelineEventType);
        }

        public bool Equals(TimelineEventType? other)
        {
            if (other is null)
            {
                return false;
            }

            return Code == other.Code;
        }
    }
}
