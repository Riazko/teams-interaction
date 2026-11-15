namespace TeamProject.Shared.EventBus
{
    public interface IEventBus
    {
        /// <summary>
        /// Уведомить о произошедшем событии
        /// </summary>
        public Task PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken = default)
            where TEvent : class, IEvent;
    }
}
