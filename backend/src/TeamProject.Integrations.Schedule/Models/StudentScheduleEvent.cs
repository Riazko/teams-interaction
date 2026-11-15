using TeamProject.Integrations.Schedule.Contract.Models;

namespace TeamProject.Integrations.Schedule.Models
{
    internal class StudentScheduleEvent(string id, string discipline, DateOnly date, TimeOnly beginTime, TimeOnly endTime) : IStudentScheduleEvent
    {
        public string Id { get; } = id;

        public string Discipline { get; } = discipline;

        public DateOnly Date { get; } = date;

        public TimeOnly BeginTime { get; } = beginTime;
        public TimeOnly EndTime { get; } = endTime;
    }
}
