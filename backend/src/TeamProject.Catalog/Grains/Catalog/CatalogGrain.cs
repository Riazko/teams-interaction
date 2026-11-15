using TeamProject.Catalog.Contract.Models;
using TeamProject.Catalog.Contract.Queries;
using TeamProject.Catalog.Parsers;
using TeamProject.Catalog.Serializers;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Infrastructure.ElasticSearch;
using TeamProject.Shared;

namespace TeamProject.Catalog.Grains.Catalog
{
    internal class CatalogGrain(ElasticSearchClient esClient) : Grain, ICatalogGrain
    {
        private const string INDEX_NAME = "workspace";

        public async Task CreateIndexAsync(CancellationToken cancellationToken = default)
        {
            await esClient
                .UseIndex(INDEX_NAME)
                .CreateAsync(CreateCatalogIndexSerializer.GetQuery(), cancellationToken);
        }

        public async Task<long> CountAsync(CountCatalogQuery query, CancellationToken cancellationToken = default)
        {
            var serializer = new CountCatalogQuerySerializer(query);

            return await esClient
                .UseIndex(INDEX_NAME)
                .CountAsync(serializer.Serialize(), cancellationToken);
        }

        public async Task<Paginated<CatalogItemDTO>> SearchAsync(GetCatalogQuery query, CancellationToken cancellationToken = default)
        {
            var serializer = new GetCatalogQuerySerializer(query);

            var searchResult = await esClient
                .UseIndex(INDEX_NAME)
                .SearchAsync(serializer.Serialize(), CatalogItemParser.Parse, cancellationToken);

            return new Paginated<CatalogItemDTO>(searchResult.Hits.Hits.Select(x => x.Source), searchResult.Hits.Total.Value);
        }

        public async Task<RolesCount> CountRolesAsync(CountRolesQuery query, CancellationToken cancellationToken = default)
        {
            var pageNumber = 1;
            var pageSize = 500;
            var total = 0;
            var curators = new HashSet<string>();
            var students = new HashSet<string>();

            do
            {
                var newQuery = MapQuery(query, new Pagination(pageNumber, pageSize));
                var serializer = new GetCatalogQuerySerializer(newQuery);

                var searchResult = await esClient.UseIndex(INDEX_NAME).SearchAsync(serializer.Serialize(), CatalogItemParser.Parse, cancellationToken);

                total = searchResult.Hits.Total.Value;

                foreach (var item in searchResult.Hits.Hits)
                {
                    if (item.Source.MainCurator is not null)
                    {
                        curators.Add(item.Source.MainCurator.PersonName);
                    }
                    foreach (var curator in item.Source.AdditionalCurators)
                    {
                        curators.Add(curator.PersonName);
                    }
                    foreach (var student in item.Source.Students)
                    {
                        students.Add(student.PersonName);
                    }
                }
                pageNumber++;
            }
            while (pageNumber * pageSize < total);

            return new RolesCount(curators.Count, students.Count);
        }

        private static GetCatalogQuery MapQuery(CountRolesQuery query, Pagination pagination)
        {
            return new GetCatalogQuery(query.EduPeriod, query.ProjectInstanceStatus)
            {
                NumberOfIterations = query.NumberOfIterations,
                NumberOfStudents = query.NumberOfStudents,
                OnlyWithExternalCurator = query.OnlyWithExternalCurator,
                OnlyWithoutCurator = query.OnlyWithoutCurator,
                ProgramIds = query.ProgramIds,
                SearchQuery = query.SearchQuery,
                Pagination = pagination,
            };
        }
    }
}
