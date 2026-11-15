using Microsoft.Extensions.Logging;
using System.Text;
using TeamProject.Presentation.Consumer.Implementation.Messages;

namespace TeamProject.Presentation.Consumer.Implementation
{
    internal class ServiceBusActiveClient(
        IServiceBusConsumerSettings settings,
        IHttpClientFactory httpClientFactory,
        ILogger<ServiceBusActiveClient> logger)
    {
        public async Task<IncomingMessage?> ReceiveAsync(string channel, CancellationToken cancellationToken = default)
        {
            var httpClient = httpClientFactory.CreateClient();

            var httpRequest = new HttpRequestMessage(HttpMethod.Get, $"{settings.BaseUrl}/api/channel/{channel}/message");

            httpRequest.Headers.Add("Client-Id", settings.AuthKey);

            var httpResponse = await httpClient.SendAsync(httpRequest, cancellationToken);

            if (httpResponse.IsSuccessStatusCode)
            {
                try
                {
                    var responseStr = await httpResponse.Content.ReadAsStringAsync(cancellationToken);

                    return IncomingMessage.Parse(responseStr);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Не удалось получить данные из входящего пакета lk-connect");
                }
            }

            return null;
        }

        public async Task AckReceivedMessage(string channel, long messageId, bool success, string? message, CancellationToken cancellationToken)
        {
            string json = new AckMessage(success, message).Serialize();

            var httpClient = httpClientFactory.CreateClient();

            var httpRequest = new HttpRequestMessage(HttpMethod.Put, $"{settings.BaseUrl}/api/channel/{channel}/message/{messageId}/ack");

            httpRequest.Headers.Add("Client-Id", settings.AuthKey);

            httpRequest.Content = new StringContent(json, Encoding.UTF8, "application/json");

            var httpResponse = await httpClient.SendAsync(httpRequest, cancellationToken);

            if (!httpResponse.IsSuccessStatusCode)
            {
                var responseText = await httpResponse.Content.ReadAsStringAsync(cancellationToken);

                logger.LogError("Не удалось подтвердить получение сообщения #{messageId} из lk-connect (HTTP код {statusCode}, ответ сервера: {responseText})", messageId, httpResponse.StatusCode, responseText);
            }
        }
    }
}
