namespace TeamProject.Shared.EventBus
{
    /// <summary>
    /// Подписка на событие
    /// </summary>
    public interface IEventSubscription
    {
        /// <summary>
        /// Тип события
        /// </summary>
        Type EventType { get; }

        /// <summary>
        /// Тип обработчика
        /// </summary>
        Type HandlerType { get; }

        /// <summary>
        /// Вызвать обработчик события
        /// </summary>
        Task HandleAsync(IServiceProvider serviceProvider, object @event, CancellationToken cancellationToken);
    }
}
