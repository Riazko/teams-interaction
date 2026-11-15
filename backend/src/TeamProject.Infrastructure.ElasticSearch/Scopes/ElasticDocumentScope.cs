using JsonHttpClient;
using System.Text.Json;
using TeamProject.Infrastructure.ElasticSearch.Context;
using static TeamProject.Infrastructure.ElasticSearch.ElasticSearchClient;

namespace TeamProject.Infrastructure.ElasticSearch.Scopes
{
    internal class ElasticDocumentScope(HttpClientContext context, string indexName, string docId) : IDocumentScope
    {
        public async Task IndexAsync(Action<Utf8JsonWriter> writer, CancellationToken cancellationToken = default)
        {
            using var content = new Utf8JsonStreamContent(writer);

            var httpRequest = PrepareHttpRequest(HttpMethod.Put, $"{context.BaseUrl}/{indexName}/_doc/{docId}", content);

            var response = await context.HttpClient.SendAsync(httpRequest, cancellationToken);

            response.EnsureSuccessStatusCode();
        }

        /// <summary>
        /// Частичное обновление документа
        /// </summary>
        public async Task UpdateAsync(Action<Utf8JsonWriter> writer, CancellationToken cancellationToken = default)
        {
            using var content = new Utf8JsonStreamContent(writer);

            var httpRequest = PrepareHttpRequest(HttpMethod.Post, $"{context.BaseUrl}/{indexName}/_update/{docId}", content);

            string requestBody = await httpRequest.Content!.ReadAsStringAsync(cancellationToken);

            var response = await context.HttpClient.SendAsync(httpRequest, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                var responseString = await response.Content.ReadAsStringAsync(cancellationToken);

                throw new ApplicationException("Failed to update index");
            }

            response.EnsureSuccessStatusCode();
        }

        /// <summary>
        /// Удаление документа
        /// </summary>
        public async Task DeleteAsync(CancellationToken cancellationToken = default)
        {
            var request = PrepareHttpRequest(HttpMethod.Put, $"{context.BaseUrl}/{indexName}/_doc/{docId}");

            var response = await context.HttpClient.SendAsync(request, cancellationToken);

            response.EnsureSuccessStatusCode();
        }

        private HttpRequestMessage PrepareHttpRequest(HttpMethod httpMethod, string relativeUrl, HttpContent? requestBody = null)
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
