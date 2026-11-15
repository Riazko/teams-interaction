using Microsoft.Extensions.Options;
using System.Text;
using System.Text.Json;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Integrations.Users.Contract;
using TeamProject.Integrations.Users.Contract.Models;
using TeamProject.Integrations.Users.Parsers;

namespace TeamProject.Integrations.Users
{
    internal class UserService(IOptions<UserServiceConfiguration> options, IHttpClientFactory httpClientFactory) : IUserService
    {
        private readonly string serviceUrl = options.Value.GetBaseUrl();
        private readonly string serviceAuth = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{options.Value.GetUsername()}:{options.Value.GetPassword()}"));

        public async Task<IExternalUser?> GetUserByIdAsync(string username, CancellationToken cancellationToken = default)
        {
            var json = await LoadAsync($"{serviceUrl}/person?username={username}", cancellationToken);

            if (string.IsNullOrEmpty(json))
            {
                return null;
            }

            return UserParser.Parse(json);
        }

        public async Task<IExternalUser?> GetUserByStudentIdAsync(string studentId, CancellationToken cancellationToken = default)
        {
            var json = await LoadAsync($"{serviceUrl}/id?roleid={studentId}", cancellationToken);

            if (string.IsNullOrEmpty(json))
            {
                return null;
            }

            return UserParser.Parse(json);
        }

        public async Task<Dictionary<AccountName, UserGuid>> GetUserGuidByAccountNamesAsync(IEnumerable<AccountName> usernames, CancellationToken cancellationToken = default)
        {
            var result = new Dictionary<AccountName, UserGuid>();

            using var stream = new MemoryStream();
            using var writer = new Utf8JsonWriter(stream);

            writer.WriteStartArray();
            foreach (var username in usernames)
            {
                writer.WriteStringValue(username.ToString());
            }
            writer.WriteEndArray();
            writer.Flush();

            string jsonBody = Encoding.UTF8.GetString(stream.ToArray());

            var json = await LoadAsync($"{serviceUrl}/info?expired=true", jsonBody, cancellationToken);

            if (string.IsNullOrWhiteSpace(json))
            {
                return result;
            }

            using JsonDocument document = JsonDocument.Parse(json);

            if (document.RootElement.ValueKind == JsonValueKind.Array)
            {
                foreach (var userJsonElement in document.RootElement.EnumerateArray())
                {
                    string? personId = null;

                    if (userJsonElement.TryGetProperty("id", out var personIdJsonElement))
                    {
                        personId = personIdJsonElement.GetString();
                    }

                    Guid? personGuid = null;

                    if (userJsonElement.TryGetProperty("guid", out var personGuidJsonElement))
                    {
                        if (personGuidJsonElement.TryGetGuid(out var personGuidValue))
                        {
                            personGuid = personGuidValue;
                        }
                    }

                    if (string.IsNullOrEmpty(personId) || !personGuid.HasValue || personGuid.Equals(Guid.Empty))
                    {
                        continue;
                    }

                    result.Add(new(personId), new(personGuid.Value));
                }
            }

            return result;
        }

        private async Task<string?> LoadAsync(string url, CancellationToken cancellationToken = default)
        {
            var httpClient = httpClientFactory.CreateClient();

            var httpRequest = new HttpRequestMessage(HttpMethod.Get, url);

            httpRequest.Headers.Add("Authorization", $"Basic {serviceAuth}");

            var httpResponse = await httpClient.SendAsync(httpRequest, cancellationToken);

            if (!httpResponse.IsSuccessStatusCode)
            {
                return null;
            }

            return await httpResponse.Content.ReadAsStringAsync(cancellationToken);
        }

        private async Task<string?> LoadAsync(string url, string json, CancellationToken cancellationToken = default)
        {
            var httpClient = httpClientFactory.CreateClient();

            var httpRequest = new HttpRequestMessage(HttpMethod.Post, url);

            httpRequest.Headers.Add("Authorization", $"Basic {serviceAuth}");

            httpRequest.Content = new StringContent(json, Encoding.UTF8, "application/json");

            var httpResponse = await httpClient.SendAsync(httpRequest, cancellationToken);

            if (!httpResponse.IsSuccessStatusCode)
            {
                return null;
            }

            return await httpResponse.Content.ReadAsStringAsync(cancellationToken);
        }
    }
}
