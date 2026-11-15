using JsonWriterExtensions;
using Microsoft.Extensions.Logging;
using System.Text;
using System.Text.Json;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Infrastructure.ElasticSearch;
using TeamProject.Modules.Companies.Contract.Models;
using TeamProject.Shared;

namespace TeamProject.Modules.Companies.Grains.CompanyIndex
{
    internal class CompanyIndexGrain(
        ElasticSearchClient esClient,
        ILogger<CompanyIndexGrain> logger) : Grain, ICompanyIndexGrain
    {
        private const string INDEX_NAME = "company";

        public async Task<Paginated<CompanyDetails>> FindAsync(string? searchTerm, Pagination pagination, CancellationToken cancellationToken = default)
        {
            var query = BuildSearchQuery(searchTerm, pagination);

            var searchResponse = await esClient
                .UseIndex(INDEX_NAME)
                .SearchAsync(query, ParseFoundCompany, cancellationToken);

            return new Paginated<CompanyDetails>([.. searchResponse.Hits.Hits.Select(x => x.Source)], searchResponse.Hits.Total.Value);
        }

        public async Task CreateIndexAsync(CancellationToken cancellationToken = default)
        {
            await esClient
                .UseIndex(INDEX_NAME)
                .CreateAsync(BuildCreateIndexQuery(), cancellationToken);

            logger.LogInformation("Индекс успешно создан");

            DeactivateOnIdle();
        }

        public async Task DeleteIndexAsync(CancellationToken cancellationToken = default)
        {
            var indexExists = true;
            try
            {
                await esClient
                    .UseIndex(INDEX_NAME)
                    .ExistsAsync(cancellationToken);
            }
            catch
            {
                indexExists = false;
            }

            if (indexExists)
            {
                await esClient
                    .UseIndex(INDEX_NAME)
                    .DeleteAsync(cancellationToken);

                logger.LogInformation("Индекс успешно удален");
            }

            DeactivateOnIdle();
        }

        public async Task BulkIndexAsync(IEnumerable<CompanyDetails> companies, CancellationToken cancellationToken = default)
        {
            var query = new Dictionary<string, string>();

            foreach (var company in companies)
            {
                query.Add(company.Id.ToString(), $"{{\"id\":\"{company.Id}\", \"inn\": \"{company.Inn}\", \"name\": \"{company.DisplayedName}\"}}");
            }

            await esClient
                .UseIndex(INDEX_NAME)
                .BulkIndexAsync(query, cancellationToken);
        }

        private static string BuildSearchQuery(string? searchTerm, Pagination pagination)
        {
            using var stream = new MemoryStream();
            using var writer = new Utf8JsonWriter(stream);

            using (writer.WriteObject())
            {
                #region query

                using (writer.WriteObject("query"))
                {
                    using (writer.WriteObject("bool"))
                    {
                        if (!string.IsNullOrWhiteSpace(searchTerm))
                        {
                            using (writer.WriteArray("should"))
                            {
                                using (writer.WriteObject())
                                {
                                    using (writer.WriteObject("wildcard"))
                                    {
                                        using (writer.WriteObject("inn"))
                                        {
                                            writer.WriteString("value", $"*{searchTerm}*");
                                            writer.WriteNumber("boost", 2.0);
                                        }
                                    }
                                }
                                using (writer.WriteObject())
                                {
                                    using (writer.WriteObject("wildcard"))
                                    {
                                        using (writer.WriteObject("name.keyword"))
                                        {
                                            writer.WriteString("value", $"*{searchTerm}*");
                                            writer.WriteNumber("boost", 1.5);
                                        }
                                    }
                                }
                                using (writer.WriteObject())
                                {
                                    using (writer.WriteObject("match"))
                                    {
                                        using (writer.WriteObject("name.ru"))
                                        {
                                            writer.WriteString("query", searchTerm);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                #endregion

                #region sort

                using (writer.WriteArray("sort"))
                {
                    using (writer.WriteObject())
                    {
                        using (writer.WriteObject("name.keyword"))
                        {
                            writer.WriteString("order", "asc");
                        }
                    }
                }

                #endregion

                writer.WriteNumber("from", pagination.PageSize * (pagination.PageNumber - 1));
                writer.WriteNumber("size", pagination.PageSize);
            }
            writer.Flush();

            return Encoding.UTF8.GetString(stream.ToArray());
        }

        private static string BuildCreateIndexQuery()
        {
            using var stream = new MemoryStream();
            using var writer = new Utf8JsonWriter(stream);

            using (writer.WriteObject())
            {
                #region index settings

                using (writer.WriteObject("settings"))
                {
                    using (writer.WriteObject("analysis"))
                    {
                        using (writer.WriteObject("filter"))
                        {
                            using (writer.WriteObject("russian_stop"))
                            {
                                writer.WriteString("type", "stop");
                                writer.WriteString("stopwords", "_russian_");
                            }
                            using (writer.WriteObject("russian_stemmer"))
                            {
                                writer.WriteString("type", "stemmer");
                                writer.WriteString("language", "russian");
                            }
                        }
                        using (writer.WriteObject("analyzer"))
                        {
                            using (writer.WriteObject("ru_analyzer"))
                            {
                                writer.WriteString("type", "custom");
                                writer.WriteString("tokenizer", "standard");
                                using (writer.WriteArray("filter"))
                                {
                                    writer.WriteStringValue("lowercase");
                                    writer.WriteStringValue("russian_stop");
                                    writer.WriteStringValue("russian_stemmer");
                                }
                            }
                        }
                    }
                }

                #endregion

                #region index mappings

                using (writer.WriteObject("mappings"))
                {
                    using (writer.WriteObject("properties"))
                    {
                        using (writer.WriteObject("id"))
                        {
                            writer.WriteString("type", "keyword");
                        }
                        using (writer.WriteObject("inn"))
                        {
                            writer.WriteString("type", "keyword");
                        }
                        using (writer.WriteObject("name"))
                        {
                            writer.WriteString("type", "text");
                            using (writer.WriteObject("fields"))
                            {
                                using (writer.WriteObject("ru"))
                                {
                                    writer.WriteString("type", "text");
                                    writer.WriteString("analyzer", "ru_analyzer");
                                }
                                using (writer.WriteObject("keyword"))
                                {
                                    writer.WriteString("type", "keyword");
                                    writer.WriteNumber("ignore_above", 256);
                                }
                            }
                        }
                    }
                }

                #endregion
            }
            writer.Flush();

            return Encoding.UTF8.GetString(stream.ToArray());
        }

        private static CompanyDetails ParseFoundCompany(JsonElement jsonElement)
        {
            var id = jsonElement.GetProperty("id").GetGuid();
            var inn = jsonElement.GetProperty("inn").GetString() ?? string.Empty;
            var name = jsonElement.GetProperty("name").GetString() ?? string.Empty;

            return new CompanyDetails(new(id), new(inn), name);
        }
    }
}
