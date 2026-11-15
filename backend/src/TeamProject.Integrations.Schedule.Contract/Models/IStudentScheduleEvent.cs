namespace TeamProject.Integrations.Schedule.Contract.Models
{
    public interface IStudentScheduleEvent
    {
        public string Id { get; }

        public string Discipline { get; }

        public DateOnly Date { get; }

        public TimeOnly BeginTime { get; }
        public TimeOnly EndTime { get; }
    }
}
