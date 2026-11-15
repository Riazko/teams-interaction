using Microsoft.Extensions.DependencyInjection;
using Orleans.Storage;
using TeamProject.Infrastructure.Orleans.Storage;
using TeamProject.Modules.Companies.Grains.Company;

namespace TeamProject.Modules.Companies.Storage
{
    internal class CompaniesGrainStorage(IServiceProvider serviceProvider) : IGrainStorage
    {
        public const string NAME = "companies_grain_storage";

        public Task ReadStateAsync<T>(string stateName, GrainId grainId, IGrainState<T> grainState)
        {
            return grainState switch
            {
                IGrainState<CompanyState> companyState => serviceProvider.GetRequiredService<ITypedGrainStateStorage<CompanyState>>().ReadStateAsync(grainId, companyState),
                _ => throw new NotSupportedException($"Тип стейта {typeof(T).Name} не поддерживается этим провайдером")
            };
        }

        public Task WriteStateAsync<T>(string stateName, GrainId grainId, IGrainState<T> grainState)
        {
            return grainState switch
            {
                IGrainState<CompanyState> companyState => serviceProvider.GetRequiredService<ITypedGrainStateStorage<CompanyState>>().WriteStateAsync(grainId, companyState),
                _ => throw new NotSupportedException($"Тип стейта {typeof(T).Name} не поддерживается этим провайдером")
            };
        }

        public Task ClearStateAsync<T>(string stateName, GrainId grainId, IGrainState<T> grainState)
        {
            return grainState switch
            {
                IGrainState<CompanyState> companyState => serviceProvider.GetRequiredService<ITypedGrainStateStorage<CompanyState>>().ClearStateAsync(grainId, companyState),
                _ => throw new NotSupportedException($"Тип стейта {typeof(T).Name} не поддерживается этим провайдером")
            };
        }
    }
}
