using System.Text.Json;
using TeamProject.Domain.ValueObjects.Organization;
using TeamProject.Infrastructure.ElasticSearch;

namespace TeamProject.Modules.Companies.Grains.CompanyIndexDocument
{
    internal class CompanyIndexDocumentGrain(ElasticSearchClient esClient) : Grain, ICompanyIndexDocumentGrain
    {
        private const string INDEX_NAME = "company";

        public async Task IndexAsync(INN inn, OrganizationName name, CancellationToken cancellationToken = default)
        {
            var companyId = this.GetPrimaryKey();

            await esClient
                .UseIndex(INDEX_NAME)
                .UseDocument(companyId)
                .IndexAsync(writer => new IndexCompanyRequest(companyId, inn, name).WriteJson(writer), cancellationToken);
        }

        private class IndexCompanyRequest(Guid companyId, INN inn, OrganizationName name) : ElasticRequest
        {
            public override void WriteJson(Utf8JsonWriter writer)
            {
                writer.WriteStartObject();
                writer.WriteString("id", companyId);
                writer.WriteString("inn", inn.Value);
                writer.WriteString("name", name.Value);
                writer.WriteEndObject();
            }
        }
    }
}
