using Microsoft.Extensions.DependencyInjection;
using Orleans.Storage;
using TeamProject.Modules.Periods.Storage.Data;

namespace TeamProject.Modules.Periods.Storage
{
    public static class PeriodsModuleRegistration
    {
        public static ISiloBuilder AddPeriodsGrainStorage(this ISiloBuilder builder)
        {
            builder.Services.AddKeyedSingleton<IGrainStorage>(nameof(PeriodsState), (sp, key) =>
            {
                return ActivatorUtilities.CreateInstance<PeriodsGrainStorage>(sp);
            });

            return builder;
        }

        public static IServiceCollection AddPeriodsModule(this IServiceCollection services)
        {
            services.AddDbContext<PeriodsDbContext>();

            return services;
        }
    }
}
