namespace TeamProject.Integrations.Schedule.Contract.Models
{
    public interface ITeacherScheduleEvent
    {
        public long Id { get; }

        public string Discipline { get; }

        public DateOnly Date { get; }

        public TimeOnly BeginTime { get; }
        public TimeOnly EndTime { get; }
    }
}
