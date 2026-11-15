using Microsoft.Extensions.DependencyInjection;
using TeamProject.Catalog.Contract;
using TeamProject.Catalog.Endpoints;
using TeamProject.Domain.Shared.Modularity;
using TeamProject.Infrastructure.ElasticSearch;
using TeamProject.Module;

namespace TeamProject.Catalog
{
    /// <summary>
    /// Модуль "Каталог проектов"
    /// </summary>
    public class CatalogModuleRegistration : IModule
    {
        public void Register(IServiceCollection services)
        {
            services.AddSingleton<ElasticSearchClient>();

            services.AddSingleton<ICatalogModule, CatalogModule>();

            services.RegisterEndpoint<CountCatalogEndpoint>();
            services.RegisterEndpoint<CountRolesEndpoint>();
            services.RegisterEndpoint<GetCatalogEndpoint>();
        }
    }
}
