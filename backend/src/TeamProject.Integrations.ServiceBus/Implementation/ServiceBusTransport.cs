using System.Text;
using System.Text.Json;

namespace TeamProject.Integrations.ServiceBus.Implementation
{
    internal class ServiceBusTransport(IServiceBusPublisherSettings settings, IHttpClientFactory httpClientFactory)
    {
        public async Task<long> SendAsync(ServiceBusOutboxMessage message, CancellationToken cancellationToken = default)
        {
            using var stream = new MemoryStream();
            using var writer = new Utf8JsonWriter(stream);

            writer.WriteStartObject();
            writer.WriteString("entity", message.Entity);
            writer.WriteString("action", message.Action);
            writer.WriteString("dataType", "JSON");
            writer.WriteString("data", message.GetBase64SerializedPayload());
            writer.WriteEndObject();
            writer.Flush();

            var jsonRequestBody = Encoding.UTF8.GetString(stream.ToArray());

            var httpClient = httpClientFactory.CreateClient();

            var httpRequest = new HttpRequestMessage(HttpMethod.Put, $"{settings.BaseUrl}/api/channel/{message.Channel}");

            httpRequest.Headers.Add("Client-Id", settings.AuthKey);
            httpRequest.Content = new StringContent(jsonRequestBody, Encoding.UTF8, "application/json");

            var httpResponse = await httpClient.SendAsync(httpRequest, cancellationToken);

            var responseStr = await httpResponse.Content.ReadAsStringAsync(cancellationToken);

            if (httpResponse.IsSuccessStatusCode)
            {
                return long.Parse(responseStr);
            }
            else
            {
                throw new ApplicationException($"Сервис lk-connect вернул ошибку с кодом {httpResponse.StatusCode} и ответом: {responseStr}]");
            }
        }
    }
}
