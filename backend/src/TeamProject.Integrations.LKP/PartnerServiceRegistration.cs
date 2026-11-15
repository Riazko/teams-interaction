using Microsoft.Extensions.DependencyInjection;
using TeamProject.Integrations.LKP.Contract;

namespace TeamProject.Integrations.LKP
{
    public static class PartnerServiceRegistration
    {
        public static IServiceCollection UsePartnerService(this IServiceCollection services, Action<PartnerServiceConfiguration> options)
        {
            services.AddHttpClient();
            services.Configure(options);
            services.AddSingleton<IPartnerService, PartnerService>();

            return services;
        }
    }
}
