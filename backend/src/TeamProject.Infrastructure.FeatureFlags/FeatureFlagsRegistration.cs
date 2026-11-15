using Microsoft.Extensions.DependencyInjection;
using Orleans.Storage;
using TeamProject.Infrastructure.FeatureFlags.Data;
using TeamProject.Infrastructure.FeatureFlags.Implementation;
using TeamProject.Infrastructure.FeatureFlags.Storage;
using TeamProject.Platform.FeatureFlags;

namespace TeamProject.Infrastructure.FeatureFlags
{
    public static class FeatureFlagsRegistration
    {
        public static ISiloBuilder AddFeatureFlagsStorage(this ISiloBuilder builder)
        {
            builder.Services.AddKeyedSingleton<IGrainStorage>(FeatureFlagGrainStorage.NAME, (sp, key) =>
            {
                return ActivatorUtilities.CreateInstance<FeatureFlagGrainStorage>(sp);
            });

            return builder;
        }

        /// <summary>
        /// Зарегистрировать реализацию сервиса фиче-флагов
        /// </summary>
        public static IServiceCollection AddFeatureFlags(this IServiceCollection services)
        {
            services.AddDbContext<FeatureFlagDbContext>();

            services.AddSingleton<FeatureRegistry>();

            services.AddSingleton<IFeatureRegistry>(sp => sp.GetRequiredService<FeatureRegistry>());
            services.AddSingleton<IFeatureFlags, FeatureFlagsService>();

            services.AddHostedService<FeatureFlagsStartupTask>();


            return services;
        }
    }
}
