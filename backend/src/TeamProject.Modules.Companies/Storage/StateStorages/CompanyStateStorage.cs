using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Orleans.Storage;
using TeamProject.Domain.ValueObjects.Organization;
using TeamProject.Infrastructure.Orleans.Storage;
using TeamProject.Modules.Companies.Data;
using TeamProject.Modules.Companies.Grains.Company;

namespace TeamProject.Modules.Companies.Storage.StateStorages
{
    internal class CompanyStateStorage(IServiceProvider serviceProvider) : ITypedGrainStateStorage<CompanyState>
    {
        private static OrganizationId GetEntityId(GrainId grainId)
        {
            if (!grainId.TryGetGuidKey(out var companyId, out _))
            {
                throw new ArgumentException("Идентификатор организации должен быть гуидом");
            }
            return new(companyId);
        }

        public async Task ReadStateAsync(GrainId grainId, IGrainState<CompanyState> grainState, CancellationToken cancellationToken = default)
        {
            using var scope = serviceProvider.CreateScope();

            var dbContext = scope.ServiceProvider.GetRequiredService<CompaniesDbContext>();

            var entity = await dbContext.Companies
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == GetEntityId(grainId), cancellationToken: cancellationToken);

            grainState.State = new CompanyState();

            if (entity is not null)
            {
                grainState.State.Inn = entity.Inn;
                grainState.State.DisplayedName = entity.DisplayedName;

                grainState.ETag = entity.Version.ToString();
                grainState.RecordExists = true;
            }
            else
            {
                
                grainState.RecordExists = false;
                grainState.ETag = EntityVersion.Initial.ToString();
            }
        }

        public async Task WriteStateAsync(GrainId grainId, IGrainState<CompanyState> grainState, CancellationToken cancellationToken = default)
        {
            using var scope = serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<CompaniesDbContext>();

            var grainStateData = grainState.State;

            if (grainState.RecordExists)
            {
                var version = EntityVersion.FromETag(grainState.ETag);

                var rowsAffected = await dbContext.Companies
                    .Where(x => x.Id == GetEntityId(grainId))
                    .Where(x => x.Version == version)
                    .ExecuteUpdateAsync(x => x
                        .SetProperty(p => p.Inn, grainStateData.Inn)
                        .SetProperty(p => p.DisplayedName, grainStateData.DisplayedName)
                        .SetProperty(p => p.UpdatedAt, DateTime.UtcNow)
                        .SetProperty(p => p.Version, version.Next),
                        cancellationToken: cancellationToken);

                if (rowsAffected == 0)
                {
                    throw new InconsistentStateException($"Version mismatch for grain {grainId}. Expected version: {grainState.ETag}");
                }

                grainState.ETag = version.Next.ToString();
            }
            else
            {
                dbContext.Companies.Add(new CompanyEntity(GetEntityId(grainId), grainStateData.Inn, grainStateData.DisplayedName));

                await dbContext.SaveChangesAsync(cancellationToken);
            }

            grainState.RecordExists = true;
        }

        public Task ClearStateAsync(GrainId grainId, IGrainState<CompanyState> grainState, CancellationToken cancellationToken = default)
        {
            throw new InvalidOperationException("Удалять организации запрещено");
        }
    }
}
