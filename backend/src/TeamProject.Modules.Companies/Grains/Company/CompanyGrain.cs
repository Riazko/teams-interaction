using TeamProject.Domain.ValueObjects.Organization;
using TeamProject.Modules.Companies.Contract.Events;
using TeamProject.Modules.Companies.Contract.Models;
using TeamProject.Modules.Companies.Storage;
using TeamProject.Shared.EventBus;

namespace TeamProject.Modules.Companies.Grains.Company
{
    internal class CompanyGrain(
        [PersistentState(nameof(CompanyState), CompaniesGrainStorage.NAME)] IPersistentState<CompanyState> grainState,
        IEventBus eventBus) : Grain, ICompanyGrain
    {
        private OrganizationId GetCompanyId() => new(this.GetPrimaryKey());

        public Task<bool> ExistsAsync(CancellationToken cancellationToken = default) => Task.FromResult(grainState.RecordExists);

        public Task<CompanyDetails> GetDetailsAsync(CancellationToken cancellationToken = default)
        {
            if (grainState.RecordExists)
            {
                var company = new CompanyDetails(GetCompanyId(), grainState.State.Inn, grainState.State.DisplayedName);

                return Task.FromResult(company);
            }
            throw new CompanyDoesNotExistException(GetCompanyId());
        }

        public async Task UpdateAsync(OrganizationName displayedName, INN inn, CancellationToken cancellationToken = default)
        {
            var companyId = GetCompanyId();

            var isDisplaedNameChanged = grainState.RecordExists && (grainState.State.DisplayedName != displayedName);

            grainState.State.DisplayedName = displayedName;
            grainState.State.Inn = inn;

            await grainState.WriteStateAsync(cancellationToken);

            if (isDisplaedNameChanged)
            {
                await eventBus.PublishAsync(new CompanyTitleChanged(companyId, displayedName), cancellationToken);
            }
        }

        internal class CompanyDoesNotExistException(OrganizationId id) : InvalidOperationException($"Организация [{id}] не найдена")
        {
        }
    }
}
