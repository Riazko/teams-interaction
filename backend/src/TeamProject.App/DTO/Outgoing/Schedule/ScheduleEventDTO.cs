using TeamProject.Domain.ValueObjects.Shared;

namespace TeamProject.App.DTO.Outgoing.Schedule
{
    public class ScheduleEventDTO(string discipline, DateOnly date, TimeRange timeRange)
    {
        public string Discipline { get; } = discipline;

        public DateTime Beginning { get; } = new DateTime(date.Year, date.Month, date.Day, timeRange.Beginning.Hour, timeRange.Beginning.Minute, 0);

        public DateTime Ending { get; } = new DateTime(date.Year, date.Month, date.Day, timeRange.Ending.Hour, timeRange.Ending.Minute, 0);
    }
}
