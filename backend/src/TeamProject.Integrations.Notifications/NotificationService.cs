using Microsoft.Extensions.Options;
using System.Text;
using System.Text.Json;
using TeamProject.Integrations.Notifications.Contract;

namespace TeamProject.Integrations.Notifications
{
    internal class NotificationService(IOptions<NotificationServiceConfiguration> options, IHttpClientFactory httpClientFactory) : INotificationService
    {
        private readonly string serviceUrl = options.Value.GetBaseUrl();
        private readonly string serviceAuth = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{options.Value.GetUsername()}:{options.Value.GetPassword()}"));
        private readonly int senderId = options.Value.GetSenderId();

        public async Task NotifyAsync(string userAccountName, NotificationMessage message, NotificationChannel channels, CancellationToken cancellationToken = default)
        {
            var requestBody = BuildRequestBody(userAccountName, message, channels);

            var httpClient = httpClientFactory.CreateClient();

            var httpRequest = new HttpRequestMessage(HttpMethod.Post, $"{serviceUrl}/external/message/");

            httpRequest.Headers.Add("Authorization", $"Basic {serviceAuth}");
            httpRequest.Content = new StringContent(requestBody, Encoding.UTF8, "application/json");

            var httpResponse = await httpClient.SendAsync(httpRequest, cancellationToken);

            if (!httpResponse.IsSuccessStatusCode)
            {
                var responseStr = await httpResponse.Content.ReadAsStringAsync(cancellationToken);

                throw new NotificationServiceException($"lk-notifications-api returned HTTP {httpResponse.StatusCode} status code [response data: {responseStr}]");
            }
        }

        private string BuildRequestBody(string userAccountName, NotificationMessage message, NotificationChannel channels)
        {
            using var stream = new MemoryStream();
            using var writer = new Utf8JsonWriter(stream);

            writer.WriteStartObject();
            writer.WriteNumber("sender_id", senderId);
            writer.WriteStartArray("channel");

            if (channels.HasFlag(NotificationChannel.Email))
            {
                writer.WriteStringValue("email");
            }

            if (channels.HasFlag(NotificationChannel.MobileApp))
            {
                writer.WriteStringValue("mapp");
            }

            writer.WriteEndArray();
            writer.WriteString("subject", message.Subject);
            writer.WriteString("content", message.Message);
            writer.WriteStartArray("recipient");
            writer.WriteStringValue(userAccountName);
            writer.WriteEndArray();
            writer.WriteEndObject();
            writer.Flush();

            return Encoding.UTF8.GetString(stream.ToArray());
        }
    }
}
