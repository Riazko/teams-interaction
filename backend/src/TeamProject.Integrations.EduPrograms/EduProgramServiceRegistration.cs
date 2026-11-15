using Microsoft.Extensions.DependencyInjection;
using TeamProject.Integrations.EduPrograms.Contract;

namespace TeamProject.Integrations.EduPrograms
{
    public static class EduProgramServiceRegistration
    {
        public static IServiceCollection UseEduProgramService(this IServiceCollection services, Action<EduProgramServiceConfiguration> options)
        {
            services.AddHttpClient();
            services.Configure(options);
            services.AddSingleton<IEduProgramService, EduProgramService>();

            return services;
        }
    }
}
