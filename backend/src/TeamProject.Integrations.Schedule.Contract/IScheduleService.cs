using TeamProject.Integrations.Schedule.Contract.Models;

namespace TeamProject.Integrations.Schedule.Contract
{
    public interface IScheduleService
    {
        public Task<IEnumerable<ITeacherScheduleEvent>> GetTeacherEventsAsync(string teacherId, DateOnly date, CancellationToken cancellationToken);

        public Task<IEnumerable<IStudentScheduleEvent>> GetStudentEventsAsync(string studentId, DateOnly date, CancellationToken cancellationToken);

        public Task PublishAsync(IScheduleEventRequest request, CancellationToken cancellationToken);
    }
}
