namespace TeamProject.Shared.EventBus
{
    /// <summary>
    /// Обработчик события
    /// </summary>
    public interface IEventHandler<in TEvent> where TEvent : class, IEvent
    {
        /// <summary>
        /// Обработка события
        /// </summary>
        public Task HandleAsync(TEvent message, CancellationToken cancellationToken = default);
    }
}
