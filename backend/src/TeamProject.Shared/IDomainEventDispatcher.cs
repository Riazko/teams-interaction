namespace TeamProject.Shared
{
    public interface IDomainEventDispatcher
    {
        public Task DispatchAndClearEvents(IEnumerable<Entity> entities, CancellationToken cancellationToken = default);
    }
}
