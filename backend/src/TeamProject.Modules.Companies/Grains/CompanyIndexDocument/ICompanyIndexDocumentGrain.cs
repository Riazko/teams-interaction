using TeamProject.Domain.ValueObjects.Organization;

namespace TeamProject.Modules.Companies.Grains.CompanyIndexDocument
{
    public interface ICompanyIndexDocumentGrain : IGrainWithGuidKey
    {
        /// <summary>
        /// Проиндексировать данные о компании
        /// </summary>
        Task IndexAsync(INN inn, OrganizationName name, CancellationToken cancellationToken = default);
    }
}
