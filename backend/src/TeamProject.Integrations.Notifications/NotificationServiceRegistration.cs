using Microsoft.Extensions.DependencyInjection;
using TeamProject.Integrations.Notifications.Contract;

namespace TeamProject.Integrations.Notifications
{
    public static class NotificationServiceRegistration
    {
        public static IServiceCollection UseNotificationService(this IServiceCollection services, Action<NotificationServiceConfiguration> options)
        {
            services.AddHttpClient(nameof(NotificationService))
                .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false });

            services.Configure(options);
            services.AddSingleton<INotificationService, NotificationService>();

            return services;
        }
    }
}
