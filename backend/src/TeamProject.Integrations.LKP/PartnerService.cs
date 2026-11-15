using Microsoft.Extensions.Options;
using System.Text;
using System.Text.Json;
using TeamProject.Integrations.LKP.Contract;

namespace TeamProject.Integrations.LKP
{
    public class PartnerService(IOptions<PartnerServiceConfiguration> options, IHttpClientFactory httpClientFactory) : IPartnerService
    {
        private readonly string serviceUrl = options.Value.GetBaseUrl();
        private readonly string serviceAuth = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{options.Value.GetUsername()}:{options.Value.GetPassword()}"));

        public async Task InviteExpertsAsync(int projectId, IEnumerable<Guid> inviteIds, CancellationToken cancellationToken = default)
        {
            using var stream = new MemoryStream();
            using var writer = new Utf8JsonWriter(stream);

            writer.WriteStartObject();
            writer.WriteStartArray("expert");
            foreach (var inviteId in inviteIds)
            {
                writer.WriteStringValue(inviteId.ToString());
            }
            writer.WriteEndArray();
            writer.WriteEndObject();
            writer.Flush();

            string json = Encoding.UTF8.GetString(stream.ToArray());

            var httpClient = httpClientFactory.CreateClient();

            var httpRequest = new HttpRequestMessage(HttpMethod.Post, $"{serviceUrl}/learning/api/tp/v2/projects/{projectId}/expert-offer/");

            httpRequest.Headers.Add("Authorization", $"Basic {serviceAuth}");

            httpRequest.Content = new StringContent(json, Encoding.UTF8, "application/json");

            var httpResponse = await httpClient.SendAsync(httpRequest, cancellationToken);

            var responseStr = await httpResponse.Content.ReadAsStringAsync(cancellationToken);

            if (!httpResponse.IsSuccessStatusCode)
            {
                throw new PartnerServiceException($"Experts not created. LKP API returned HTTP {httpResponse.StatusCode} status code");
            }
        }
    }
}
