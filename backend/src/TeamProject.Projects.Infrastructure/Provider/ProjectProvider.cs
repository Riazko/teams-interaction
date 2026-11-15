using Microsoft.Extensions.Configuration;
using System.Text;
using System.Text.Json;
using TeamProject.Domain.Shared.Exceptions;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Projects.Domain.Interfaces;

namespace TeamProject.Projects.Infrastructure.Provider
{
    public class ProjectProvider(IConfiguration configuration, IHttpClientFactory httpClientFactory) : IProjectProvider
    {
        private readonly string serviceUrl = configuration["LKP_HOST"] ?? throw new InvalidConfigurationException("LKP address is not set");
        private readonly string serviceAuthUsername = configuration["LKP_USERNAME"] ?? throw new InvalidConfigurationException("LKP username is not set");
        private readonly string serviceAuthPassword = configuration["LKP_PASSWORD"] ?? throw new InvalidConfigurationException("LKP password is not set");

        public async Task NotifyAboutTeamsStatusChangedAsync(ProjectId projectId, bool hasStudents, CancellationToken cancellationToken = default)
        {
            var httpClient = httpClientFactory.CreateClient();

            var url = $"{serviceUrl}/learning/api/tp/v2/projects/{projectId.Value}/team";

            var requestData = GetNotifyAboutTeamStatusRequestPayload(hasStudents);
            var httpRequest = new HttpRequestMessage(HttpMethod.Post, url);

            var auth = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{serviceAuthUsername}:{serviceAuthPassword}"));
            httpRequest.Headers.Add("Authorization", $"Basic {auth}");

            httpRequest.Content = new StringContent(requestData, Encoding.UTF8, "application/json");

            var httpResponse = await httpClient.SendAsync(httpRequest, cancellationToken);

            if (!httpResponse.IsSuccessStatusCode)
            {
                throw new Exception($"Project teams status changing failed (HTTP code: {httpResponse.StatusCode})");
            }

            await httpResponse.Content.ReadAsStringAsync(cancellationToken);
        }

        private static string GetNotifyAboutTeamStatusRequestPayload(bool hasStudents)
        {
            using var stream = new MemoryStream();
            using var writer = new Utf8JsonWriter(stream);

            writer.WriteStartObject();
            writer.WriteBoolean("hasTeams", hasStudents);
            writer.WriteEndObject();
            writer.Flush();

            return Encoding.UTF8.GetString(stream.ToArray());
        }

        public async Task<byte[]> DownloadProjectAttachmentAsync(int projectAttachmentId, CancellationToken cancellationToken = default)
        {
            var httpClient = httpClientFactory.CreateClient();

            var url = $"{serviceUrl}/learning/file/{projectAttachmentId}/noauth";

            var httpRequest = new HttpRequestMessage(HttpMethod.Get, url);
            var httpResponse = await httpClient.SendAsync(httpRequest, cancellationToken);

            if (!httpResponse.IsSuccessStatusCode)
            {
                throw new Exception($"Project attachment loading failed (HTTP code: {httpResponse.StatusCode})");
            }

            return await httpResponse.Content.ReadAsByteArrayAsync(cancellationToken);
        }
    }
}
