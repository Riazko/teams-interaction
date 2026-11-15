using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Meeting;
using TeamProject.Domain.ValueObjects.ProjectInstance;

namespace TeamProject.App.Repositories
{
    public interface IEventRepository
    {
        public Task<IEnumerable<CalendarEvent>> GetByInstanceIdAsync(InstanceId instanceId, CancellationToken cancellationToken);

        public Task<CalendarEvent?> GetByIdAsync(MeetingId id, CancellationToken cancellationToken);

        public Task AddAsync(CalendarEvent calendarEvent, CancellationToken cancellationToken);

        public Task UpdateAsync(CalendarEvent calendarEvent, CancellationToken cancellationToken);

        public Task RemoveAsync(CalendarEvent calendarEvent, CancellationToken cancellationToken);
    }
}
