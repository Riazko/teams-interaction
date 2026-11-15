using Microsoft.Extensions.DependencyInjection;
using Orleans.Storage;
using TeamProject.Modules.Protections.Storage.Data;

namespace TeamProject.Modules.Protections.Storage
{
    public static class ProjectProtectionModuleRegistration
    {
        public static ISiloBuilder AddProjectProtectionGrainStorage(this ISiloBuilder builder)
        {
            builder.Services.AddKeyedSingleton<IGrainStorage>(nameof(ProjectProtectionState), (sp, key) =>
            {
                return ActivatorUtilities.CreateInstance<ProjectProtectionGrainStorage>(sp);
            });

            return builder;
        }

        public static IServiceCollection AddProtectionsModule(this IServiceCollection services)
        {
            services.AddDbContext<ProjectProtectionDbContext>();

            return services;
        }
    }
}
