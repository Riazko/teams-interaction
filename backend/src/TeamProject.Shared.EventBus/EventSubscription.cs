using Microsoft.Extensions.DependencyInjection;

namespace TeamProject.Shared.EventBus
{
    internal class EventSubscription<TEvent, TEventHandler> : IEventSubscription
        where TEvent : class, IEvent
        where TEventHandler : class, IEventHandler<TEvent>
    {
        public Type EventType => typeof(TEvent);

        public Type HandlerType => typeof(TEventHandler);

        public async Task HandleAsync(IServiceProvider serviceProvider, object @event, CancellationToken cancellationToken)
        {
            using var scope = serviceProvider.CreateScope();

            var handler = scope.ServiceProvider.GetRequiredService<TEventHandler>();

            if (@event is TEvent typedEvent)
            {
                await handler.HandleAsync(typedEvent, cancellationToken);
            }
        }
    }
}
