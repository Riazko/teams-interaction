using TeamProject.Integrations.Schedule.Contract.Models;

namespace TeamProject.Integrations.Schedule.Models
{
    internal class TeacherScheduleEvent(long id, string discipline, DateOnly date, TimeOnly beginTime, TimeOnly endTime) : ITeacherScheduleEvent
    {
        public long Id { get; } = id;

        public string Discipline { get; } = discipline;

        public DateOnly Date { get; } = date;

        public TimeOnly BeginTime { get; } = beginTime;
        public TimeOnly EndTime { get; } = endTime;
    }
}
