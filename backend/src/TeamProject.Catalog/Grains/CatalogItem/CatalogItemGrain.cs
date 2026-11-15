using TeamProject.Catalog.Contract.Models;
using TeamProject.Catalog.Serializers;
using TeamProject.Infrastructure.ElasticSearch;

namespace TeamProject.Catalog.Grains.CatalogItem
{
    internal class CatalogItemGrain(ElasticSearchClient esClient) : Grain, ICatalogItemGrain
    {
        private const string INDEX_NAME = "workspace";

        public async Task IndexAsync(CatalogItemDTO catalogItem, CancellationToken cancellationToken = default)
        {
            await esClient
                .UseIndex(INDEX_NAME)
                .UseDocument(this.GetPrimaryKey())
                .IndexAsync(writer => new IndexCatalogItemRequest(catalogItem).WriteJson(writer), cancellationToken);

            DeactivateOnIdle();
        }

        public async Task SetIsActiveAsync(bool isActive, CancellationToken cancellationToken = default)
        {
            await esClient
                .UseIndex(INDEX_NAME)
                .UseDocument(this.GetPrimaryKey())
                .UpdateAsync(writer =>
                {
                    writer.WriteStartObject();
                    writer.WriteStartObject("doc");
                    writer.WriteBoolean(CatalogItemFieldName.IS_ACTIVE, isActive);
                    writer.WriteEndObject();
                    writer.WriteEndObject();
                },
                cancellationToken);

            DeactivateOnIdle();
        }

        public async Task SetProjectTitleAsync(string projectTitle, CancellationToken cancellationToken = default)
        {
            await esClient
                .UseIndex(INDEX_NAME)
                .UseDocument(this.GetPrimaryKey())
                .UpdateAsync(writer =>
                {
                    writer.WriteStartObject();
                    writer.WriteStartObject("doc");
                    writer.WriteString(CatalogItemFieldName.TITLE, projectTitle);
                    writer.WriteEndObject();
                    writer.WriteEndObject();
                },
                cancellationToken);

            DeactivateOnIdle();
        }
    }
}
