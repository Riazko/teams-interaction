using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Modules.Companies.Contract.Models;
using TeamProject.Shared;

namespace TeamProject.Modules.Companies.Grains.CompanyIndex
{
    /// <summary>
    /// Управление индексом компаний в ElasticSearch
    /// </summary>
    public interface ICompanyIndexGrain : IGrainWithGuidKey
    {
        /// <summary>
        /// Поиск организаций по названию
        /// </summary>
        /// <remarks>
        /// <list type="table">
        /// <item><term>По названию</term><description>с поддержкой морфологии русского языка</description></item>
        /// <item><term>По ИНН</term><description>в том числе по его части</description></item>
        /// </list>
        /// </remarks>
        Task<Paginated<CompanyDetails>> FindAsync(string? searchTerm, Pagination pagination, CancellationToken cancellationToken = default);

        Task CreateIndexAsync(CancellationToken cancellationToken = default);

        Task DeleteIndexAsync(CancellationToken cancellationToken = default);

        Task BulkIndexAsync(IEnumerable<CompanyDetails> companies, CancellationToken cancellationToken = default);
    }
}
