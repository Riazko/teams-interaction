namespace TeamProject.Integrations.Schedule.Contract.Models
{
    public record DeleteScheduleEventRequest(string Id) : IScheduleEventRequest;
}
