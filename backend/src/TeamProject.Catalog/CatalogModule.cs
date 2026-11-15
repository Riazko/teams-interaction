using TeamProject.Catalog.Contract;
using TeamProject.Catalog.Contract.Models;
using TeamProject.Catalog.Contract.Queries;
using TeamProject.Catalog.Contract.Queries.Enums;
using TeamProject.Catalog.Grains.Catalog;
using TeamProject.Catalog.Grains.CatalogItem;
using TeamProject.Domain.ValueObjects.Period;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.Catalog
{
    internal class CatalogModule(IGrainFactory grainFactory) : ICatalogModule
    {
        public async Task UpdateAsync(CatalogItemDTO data, CancellationToken cancellationToken = default)
        {
            await grainFactory
                .GetGrain<ICatalogItemGrain>(data.Id.Value)
                .IndexAsync(data, cancellationToken);
        }

        public async Task UpdateIsActiveAsync(InstanceId id, bool isActive, CancellationToken cancellationToken = default)
        {
            await grainFactory
                .GetGrain<ICatalogItemGrain>(id.Value)
                .SetIsActiveAsync(isActive, cancellationToken);
        }

        public async Task UpdateProjectTitleAsync(InstanceId id, string projectTitle, CancellationToken cancellationToken = default)
        {
            await grainFactory
                .GetGrain<ICatalogItemGrain>(id.Value)
                .SetProjectTitleAsync(projectTitle, cancellationToken);
        }

        public async Task<IEnumerable<UserProjectRole>> GetUserProjectsAsync(EduPeriod eduPeriod, UserGuid userId, string personName, CancellationToken cancellationToken = default)
        {
            List<UserProjectRole> result = [];

            int currentPageNum = 1;
            int pageSize = 100;
            int total = 0;

            var catalogGrain = grainFactory.GetGrain<ICatalogGrain>(Guid.Empty);

            do
            {
                var query = new GetCatalogQuery(eduPeriod, ProjectInstanceStatusFilter.Active)
                {
                    OnlyForUserId = userId,
                    Pagination = new Pagination(currentPageNum, pageSize),
                };
                var searchResult = await catalogGrain.SearchAsync(query, cancellationToken);

                foreach (var x in searchResult.Items)
                {
                    string? role = null;

                    // Это не лучшая идея - определять роль пользователя, сравнивая ФИО в индексе эластика, но сроки очень уж поджимают
                    // Если в одной команде возникнут полные тезки среди разных ролей - получится не очень хорошо.
                    // TODO: сделать нормально. Пока не придумал, как именно. Возможно нужно расширить индекс, дополнив его идентификаторами пользователей.

                    if (x.Students.Any(student => student.PersonName == personName))
                    {
                        role = "student";
                    }
                    else if (x.MainCurator is not null && x.MainCurator.PersonName == personName)
                    {
                        role = "curator";
                    }
                    else if (x.AdditionalCurators.Any(curator => curator.PersonName == personName))
                    {
                        role = "curator";
                    }

                    if (role is not null)
                    {
                        result.Add(new UserProjectRole(x.Id, x.Title, x.InstanceNumber, role));
                    }
                }

                total = searchResult.Total;
                currentPageNum++;
            }
            while (currentPageNum * pageSize < total);

            return result;
        }
    }
}
