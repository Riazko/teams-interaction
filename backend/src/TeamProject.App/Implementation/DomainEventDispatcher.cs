using TeamProject.Shared;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Implementation
{
    public class DomainEventDispatcher(IEventBus eventBus) : IDomainEventDispatcher
    {
        public async Task DispatchAndClearEvents(IEnumerable<Entity> entities, CancellationToken cancellationToken = default)
        {
            var events = new List<IDomainEvent>();

            foreach (var entity in entities)
            {
                events.AddRange(entity.GetDomainEvents());

                entity.ClearDomainEvents();
            }

            foreach (var @event in events)
            {
                await eventBus.PublishAsync(@event, cancellationToken);
            }
        }
    }
}
