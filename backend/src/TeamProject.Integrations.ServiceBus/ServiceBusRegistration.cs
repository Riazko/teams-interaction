using Microsoft.Extensions.DependencyInjection;
using TeamProject.Integrations.ServiceBus.Contract;
using TeamProject.Integrations.ServiceBus.Implementation;

namespace TeamProject.Integrations.ServiceBus
{
    public static class ServiceBusRegistration
    {
        public static IServiceCollection AddServiceBusPublisher(this IServiceCollection services)
        {
            services.AddSingleton<ServiceBusOutbox>();
            services.AddSingleton<ServiceBusTransport>();
            services.AddSingleton<IServiceBusClient, ServiceBusClient>();

            services.AddHostedService<ServiceBusOutboxWorker>();

            return services;
        }
    }
}
