using System.Text;
using System.Text.Json;
using TeamProject.Infrastructure.ElasticSearch.Context;
using TeamProject.Infrastructure.ElasticSearch.Models;
using TeamProject.Infrastructure.ElasticSearch.Parsers;
using TeamProject.Infrastructure.ElasticSearch.Scopes;

namespace TeamProject.Infrastructure.ElasticSearch
{
    public class ElasticSearchClient(IElasticSettings settings, IHttpClientFactory httpClientFactory)
    {
        private readonly HttpClient httpClient = httpClientFactory.CreateClient();

        public static SearchResponse<T> ParseSearchResponse<T>(string json, Func<JsonElement, T> parser)
        {
            using var document = JsonDocument.Parse(json);

            return SearchResponseParser.ParseSearchResponse(document, parser);
        }

        public interface IIndexScope
        {
            /// <summary>
            /// Проверка существования индекса
            /// </summary>
            Task<bool> ExistsAsync(CancellationToken cancellationToken = default);

            /// <summary>
            /// Создание индекса
            /// </summary>
            Task CreateAsync(string json, CancellationToken cancellationToken = default);

            /// <summary>
            /// Удаление индекса
            /// </summary>
            Task DeleteAsync(CancellationToken cancellationToken = default);

            /// <summary>
            /// Поиск
            /// </summary>
            Task<SearchResponse<T>> SearchAsync<T>(string json, Func<JsonElement, T> documentParser, CancellationToken cancellationToken = default);

            /// <summary>
            /// Подсчет количества документов
            /// </summary>
            Task<long> CountAsync(string json, CancellationToken cancellationToken = default);

            /// <summary>
            /// Индексация пакетами
            /// </summary>
            Task BulkIndexAsync(Dictionary<string, string> documents, CancellationToken cancellationToken = default);

            /// <summary>
            /// Выбрать документ
            /// </summary>
            IDocumentScope UseDocument(string documentId);

            /// <summary>
            /// Выбрать документ
            /// </summary>
            IDocumentScope UseDocument(Guid documentId);

            /// <summary>
            /// Выбрать документ
            /// </summary>
            IDocumentScope UseDocument(long documentId);
        }

        public interface IDocumentScope
        {
            /// <summary>
            /// Полная индексация (создание или замена)
            /// </summary>
            Task IndexAsync(Action<Utf8JsonWriter> writer, CancellationToken cancellationToken = default);

            /// <summary>
            /// Частичное обновление документа
            /// </summary>
            Task UpdateAsync(Action<Utf8JsonWriter> writer, CancellationToken cancellationToken = default);

            /// <summary>
            /// Удаление документа
            /// </summary>
            Task DeleteAsync(CancellationToken cancellationToken = default);
        }

        public IIndexScope UseIndex(string indexName)
        {
            var basicAuth = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{settings.Username}:{settings.Password}"));

            var httpHeaders = new Dictionary<string, string>()
            {
                { "Authorization", $"Basic {basicAuth}" }
            };

            var context = new HttpClientContext(httpClient, httpHeaders, settings.BaseUrl);

            return new ElasticIndexScope(context, indexName);
        }
    }
}
