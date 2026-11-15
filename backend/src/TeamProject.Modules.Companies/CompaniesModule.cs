using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TeamProject.Domain.ValueObjects.Organization;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Modules.Companies.Contract;
using TeamProject.Modules.Companies.Contract.Models;
using TeamProject.Modules.Companies.Data;
using TeamProject.Modules.Companies.Grains.Company;
using TeamProject.Modules.Companies.Grains.CompanyIndex;
using TeamProject.Shared;

namespace TeamProject.Modules.Companies
{
    internal class CompaniesModule(IGrainFactory grainFactory, IServiceProvider serviceProvider, ILogger<CompaniesModule> logger) : ICompaniesModule
    {
        public async Task<Paginated<CompanyDetails>> FindCompaniesAsync(string searchTerm, Pagination pagination, CancellationToken cancellationToken = default)
        {
            var companyIndexGrain = grainFactory.GetGrain<ICompanyIndexGrain>(Guid.Empty);

            return await companyIndexGrain.FindAsync(searchTerm, pagination, cancellationToken);
        }

        public ICompany GetCompanyById(OrganizationId id)
        {
            return grainFactory.GetGrain<ICompanyGrain>(id.Value);
        }

        public async Task IndexCompaniesAsync(bool recreateIndex = false, CancellationToken cancellationToken = default)
        {
            using var scope = serviceProvider.CreateScope();

            var dbContext = scope.ServiceProvider.GetRequiredService<CompaniesDbContext>();

            int CHUNK_SIZE = 100;

            var companyIndexGrain = grainFactory.GetGrain<ICompanyIndexGrain>(Guid.Empty);

            if (recreateIndex)
            {
                await companyIndexGrain.DeleteIndexAsync(cancellationToken);
                await companyIndexGrain.CreateIndexAsync(cancellationToken);
            }

            var companies = await dbContext.Companies
                .AsNoTracking()
                .OrderByDescending(x => x.UpdatedAt)
                .ToListAsync(cancellationToken);

            var counter = 0;

            foreach (var chunk in companies.Chunk(CHUNK_SIZE))
            {
                try
                {
                    CompanyDetails[] companiesArray = [.. chunk.Select(x => new CompanyDetails(x.Id, x.Inn, x.DisplayedName))];

                    await companyIndexGrain.BulkIndexAsync(companiesArray, cancellationToken);

                    counter += chunk.Length;

                    logger.LogInformation("Обновлен индекс для {counter} организаций", counter);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Не удалось массово обновить индексы организаций");
                }
            }
        }
    }
}
