using Orleans.Concurrency;
using TeamProject.Catalog.Contract.Models;
using TeamProject.Catalog.Contract.Queries;
using TeamProject.Shared;

namespace TeamProject.Catalog.Grains.Catalog
{
    internal interface ICatalogGrain : IGrainWithGuidKey
    {
        Task CreateIndexAsync(CancellationToken cancellationToken = default);

        [ReadOnly]
        Task<long> CountAsync(CountCatalogQuery query, CancellationToken cancellationToken = default);

        [ReadOnly]
        Task<RolesCount> CountRolesAsync(CountRolesQuery query, CancellationToken cancellationToken = default);

        [ReadOnly]
        Task<Paginated<CatalogItemDTO>> SearchAsync(GetCatalogQuery query, CancellationToken cancellationToken = default);
    }
}
