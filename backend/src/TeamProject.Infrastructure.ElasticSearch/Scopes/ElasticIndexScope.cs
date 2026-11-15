using System.Text;
using System.Text.Json;
using TeamProject.Infrastructure.ElasticSearch.Context;
using TeamProject.Infrastructure.ElasticSearch.Models;
using TeamProject.Infrastructure.ElasticSearch.Parsers;
using static TeamProject.Infrastructure.ElasticSearch.ElasticSearchClient;

namespace TeamProject.Infrastructure.ElasticSearch.Scopes
{
    internal class ElasticIndexScope(HttpClientContext context, string indexName) : IIndexScope
    {
        public IDocumentScope UseDocument(string id) => new ElasticDocumentScope(context, indexName, id);

        public IDocumentScope UseDocument(Guid id) => new ElasticDocumentScope(context, indexName, id.ToString());

        public IDocumentScope UseDocument(long id) => new ElasticDocumentScope(context, indexName, id.ToString());

        public async Task<bool> ExistsAsync(CancellationToken cancellationToken = default)
        {
            var request = PrepareHttpRequest(HttpMethod.Head, $"{context.BaseUrl}/{indexName}");

            var response = await context.HttpClient.SendAsync(request, cancellationToken);
            return response.IsSuccessStatusCode;
        }

        public async Task CreateAsync(string settingsJson = "{}", CancellationToken cancellationToken = default)
        {
            var request = PrepareHttpRequest(HttpMethod.Put, $"{context.BaseUrl}/{indexName}", new StringContent(settingsJson, Encoding.UTF8, "application/json"));

            var response = await context.HttpClient.SendAsync(request, cancellationToken);

            response.EnsureSuccessStatusCode();
        }

        public async Task DeleteAsync(CancellationToken cancellationToken = default)
        {
            var request = PrepareHttpRequest(HttpMethod.Delete, $"{context.BaseUrl}/{indexName}");

            var response = await context.HttpClient.SendAsync(request, cancellationToken);

            response.EnsureSuccessStatusCode();
        }

        public async Task<SearchResponse<T>> SearchAsync<T>(string queryJson, Func<JsonElement, T> documentParser, CancellationToken cancellationToken = default)
        {
            var request = PrepareHttpRequest(HttpMethod.Post, $"{context.BaseUrl}/{indexName}/_search", new StringContent(queryJson, Encoding.UTF8, "application/json"));

            var response = await context.HttpClient.SendAsync(request, cancellationToken);

            using var responseStream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var jsonDocument = await JsonDocument.ParseAsync(responseStream, cancellationToken: cancellationToken);

            return SearchResponseParser.ParseSearchResponse(jsonDocument, documentParser);
        }

        public async Task<long> CountAsync(string queryJson, CancellationToken cancellationToken = default)
        {
            var request = PrepareHttpRequest(HttpMethod.Get, $"{context.BaseUrl}/{indexName}/_count", new StringContent(queryJson, Encoding.UTF8, "application/json"));

            var response = await context.HttpClient.SendAsync(request, cancellationToken);

            using var responseStream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var jsonDocument = await JsonDocument.ParseAsync(responseStream, cancellationToken: cancellationToken);

            var responseString = await response.Content.ReadAsStringAsync(cancellationToken);

            if (jsonDocument.RootElement.ValueKind != JsonValueKind.Object)
            {
                throw new ArgumentException("Ожидался JSON объект");
            }

            if (jsonDocument.RootElement.TryGetProperty("count", out var countJsonElement))
            {
                if (countJsonElement.TryGetInt64(out var count))
                {
                    return count;
                }
            }

            throw new ArgumentException("Ответ сервера не вернул количество документов");
        }

        public async Task BulkIndexAsync(Dictionary<string, string> documents, CancellationToken cancellationToken = default)
        {
            var sb = new StringBuilder();

            foreach (var (Id, Json) in documents)
            {
                sb.Append($"{{\"index\":{{\"_index\":\"{indexName}\",\"_id\":\"{Id}\"}}}}\n");
                sb.Append($"{Json}\n");
            }

            var request = PrepareHttpRequest(HttpMethod.Post, $"{context.BaseUrl}/_bulk", new StringContent(sb.ToString(), Encoding.UTF8, "application/x-ndjson"));

            var response = await context.HttpClient.SendAsync(request, cancellationToken);

            response.EnsureSuccessStatusCode();
        }

        private HttpRequestMessage PrepareHttpRequest(HttpMethod httpMethod, string relativeUrl, StringContent? requestBody = null)
        {
            var httpRequest = new HttpRequestMessage(httpMethod, relativeUrl);

            foreach (var (name, value) in context.HttpHeaders)
            {
                httpRequest.Headers.Add(name, value);
            }

            if (requestBody is not null)
            {
                httpRequest.Content = requestBody;
            }

            return httpRequest;
        }
    }
}
