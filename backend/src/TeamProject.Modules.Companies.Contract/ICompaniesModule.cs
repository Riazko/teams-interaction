using TeamProject.Domain.ValueObjects.Organization;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Modules.Companies.Contract.Models;
using TeamProject.Shared;

namespace TeamProject.Modules.Companies.Contract
{
    public interface ICompaniesModule
    {
        /// <summary>
        /// Вернуть "сущность" организации по ее идентификатору
        /// </summary>
        ICompany GetCompanyById(OrganizationId id);

        /// <summary>
        /// Поиск организаций
        /// </summary>
        Task<Paginated<CompanyDetails>> FindCompaniesAsync(string searchTerm, Pagination pagination, CancellationToken cancellationToken = default);

        /// <summary>
        /// Полностью обновить индекс организаций в ElasticSearch
        /// </summary>
        Task IndexCompaniesAsync(bool recreateIndex = false, CancellationToken cancellationToken = default);
    }
}
