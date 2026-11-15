using Microsoft.Extensions.DependencyInjection;

namespace TeamProject.Shared.EventBus
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection RegisterEventHandler<TEvent, TEventHandler>(this IServiceCollection services)
            where TEvent : class, IEvent
            where TEventHandler : class, IEventHandler<TEvent>
        {
            services.AddTransient<TEventHandler>();

            services.AddSingleton<IEventSubscription, EventSubscription<TEvent, TEventHandler>>();

            return services;
        }
    }
}
