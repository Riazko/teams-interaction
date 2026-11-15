namespace TeamProject.Integrations.Schedule.Contract.Models
{
    public class ChangeScheduleEventRequest(string id, string title, DateOnly date, TimeOnly beginTime, TimeOnly endTime, ScheduleEventCurator? curator, IEnumerable<string> studentIds) : IScheduleEventRequest
    {
        public string Id { get; } = id;

        public string EventDate { get; } = date.ToString("yyyy-MM-dd");

        public string BeginTime { get; } = beginTime.ToString("HH:mm");

        public string EndTime { get; } = endTime.ToString("HH:mm");

        public string Title { get; } = title;

        public string? Description { get; init; }

        public string? Placement { get; init; }

        public ScheduleEventCurator? Curator { get; } = curator;

        public IEnumerable<string> Students { get; } = studentIds;

        public string ProjectTitle { get; init; } = null!;

        public string Link => $"https://teamproject.urfu.ru/#/meetings/{Id}";
    }
}
