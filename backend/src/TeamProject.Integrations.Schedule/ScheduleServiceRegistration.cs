using Microsoft.Extensions.DependencyInjection;
using TeamProject.Integrations.Schedule.Contract;

namespace TeamProject.Integrations.Schedule
{
    public static class ScheduleServiceRegistration
    {
        public static IServiceCollection UseScheduleService(this IServiceCollection services, Action<ScheduleServiceConfiguration> options)
        {
            services.AddHttpClient();

            services.Configure(options);
            services.AddSingleton<IScheduleService, ScheduleService>();

            return services;
        }
    }
}
