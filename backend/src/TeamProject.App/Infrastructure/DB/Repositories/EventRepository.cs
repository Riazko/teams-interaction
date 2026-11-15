using Microsoft.EntityFrameworkCore;
using TeamProject.App.Infrastructure.DB.Constants;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.App.Repositories;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Meeting;
using TeamProject.Domain.ValueObjects.ProjectInstance;

namespace TeamProject.App.Infrastructure.DB.Repositories
{
    public class EventRepository : IEventRepository
    {
        private readonly TeamProjectDbContext dbContext;

        public EventRepository(TeamProjectDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<CalendarEvent>> GetByInstanceIdAsync(InstanceId instanceId, CancellationToken cancellationToken)
        {
            var entities = await dbContext.Events
                .AsNoTracking()
                .Where(x => x.InstanceId == instanceId)
                .ToArrayAsync(cancellationToken);

            return entities;
        }

        public async Task<CalendarEvent?> GetByIdAsync(MeetingId id, CancellationToken cancellationToken)
        {
            var entity = await dbContext.Events
                .Where(x => x.Id == id)
                .SingleOrDefaultAsync(cancellationToken);

            return entity;
        }

        public async Task AddAsync(CalendarEvent calendarEvent, CancellationToken cancellationToken)
        {
            var alreadyExists = await dbContext.Events.AnyAsync(x => x.Id == calendarEvent.Id, cancellationToken);

            if (alreadyExists)
            {
                throw new Exception("Entity already exists");
            }

            dbContext.Events.Add(calendarEvent);

            dbContext.Entry(calendarEvent).Property(HiddenEntityField.CREATED_AT).CurrentValue = DateTime.UtcNow;

            await dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateAsync(CalendarEvent calendarEvent, CancellationToken cancellationToken)
        {
            var entity = await dbContext.Events
                .Where(x => x.Id == calendarEvent.Id)
                .SingleOrDefaultAsync(cancellationToken);

            if (entity == null)
            {
                throw new Exception("Entity does not exist");
            }

            dbContext.Entry(calendarEvent).State = EntityState.Modified;

            await dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task RemoveAsync(CalendarEvent calendarEvent, CancellationToken cancellationToken)
        {
            var entity = await dbContext.Events
                .Where(x => x.Id == calendarEvent.Id)
                .SingleOrDefaultAsync(cancellationToken);

            if (entity == null)
            {
                throw new Exception("Entity does not exist");
            }

            dbContext.Entry(entity).Property(HiddenEntityField.IS_DELETED).CurrentValue = true;

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
