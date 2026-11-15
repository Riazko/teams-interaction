using Microsoft.Extensions.DependencyInjection;
using Orleans.Storage;
using TeamProject.Infrastructure.Orleans.Storage;
using TeamProject.Modules.Companies.Contract;
using TeamProject.Modules.Companies.Data;
using TeamProject.Modules.Companies.Grains.Company;
using TeamProject.Modules.Companies.Storage;
using TeamProject.Modules.Companies.Storage.StateStorages;

namespace TeamProject.Modules.Companies
{
    public static class CompaniesModuleRegistration
    {
        public static ISiloBuilder AddCompaniesModuleStorage(this ISiloBuilder builder)
        {
            builder.Services.AddKeyedSingleton<IGrainStorage>(CompaniesGrainStorage.NAME, (sp, key) =>
            {
                return ActivatorUtilities.CreateInstance<CompaniesGrainStorage>(sp);
            });

            return builder;
        }

        public static IServiceCollection AddCompaniesModule(this IServiceCollection services)
        {
            services.AddDbContext<CompaniesDbContext>();

            services.AddSingleton<ITypedGrainStateStorage<CompanyState>, CompanyStateStorage>();

            services.AddSingleton<ICompaniesModule, CompaniesModule>();

            return services;
        }
    }
}
