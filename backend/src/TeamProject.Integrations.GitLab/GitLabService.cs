using Microsoft.Extensions.Options;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using TeamProject.Domain.ValueObjects.GitLab;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Integrations.GitLab.Contract;
using TeamProject.Integrations.GitLab.Contract.Models;

namespace TeamProject.Integrations.GitLab
{
    internal class GitLabService(IOptions<GitLabServiceConfiguration> options, IHttpClientFactory httpClientFactory) : IGitLabService
    {
        private const string API_PATH = "api/v4";
        private const string API_PATH_GROUPS = "groups";
        private const string API_PATH_USERS = "users";
        private const string API_PATH_MEMBERS = "members";

        private readonly string gitlabApiUrl = options.Value.GetBaseUrl();
        private readonly string gitlabToken = options.Value.GetAuthToken();

        public async Task<GitLabGroupId> CreateGroupAsync(GitLabGroup group, CancellationToken cancellationToken = default)
        {
            using var stream = new MemoryStream();
            using var writer = new Utf8JsonWriter(stream);

            writer.WriteStartObject();
            writer.WriteString("name", group.Name);
            writer.WriteString("path", group.Path);

            if (!string.IsNullOrEmpty(group.Description))
            {
                writer.WriteString("description", group.Description);
            }

            writer.WriteEndObject();
            writer.Flush();

            string json = Encoding.UTF8.GetString(stream.ToArray());

            var httpClient = httpClientFactory.CreateClient();

            var httpRequest = new HttpRequestMessage(HttpMethod.Post, $"{gitlabApiUrl}/{API_PATH}/{API_PATH_GROUPS}");

            httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", gitlabToken);

            httpRequest.Content = new StringContent(json, Encoding.UTF8, "application/json");

            var httpResponse = await httpClient.SendAsync(httpRequest, cancellationToken);

            if (httpResponse.IsSuccessStatusCode)
            {
                var responseStr = await httpResponse.Content.ReadAsStringAsync(cancellationToken);

                using JsonDocument document = JsonDocument.Parse(responseStr);

                return new(document.RootElement.GetProperty("id").GetInt32());
            }
            else
            {
                throw await GetGitLabServiceExceptionAsync(httpResponse, cancellationToken);
            }
        }

        public async Task UpdateGroupAsync(GitLabGroupId groupId, GitLabGroup groupData, CancellationToken cancellationToken = default)
        {
            using var stream = new MemoryStream();
            using var writer = new Utf8JsonWriter(stream);

            writer.WriteStartObject();
            writer.WriteString("name", groupData.Name);
            writer.WriteString("path", groupData.Path);

            if (!string.IsNullOrEmpty(groupData.Description))
            {
                writer.WriteString("description", groupData.Description);
            }

            writer.WriteEndObject();
            writer.Flush();

            string json = Encoding.UTF8.GetString(stream.ToArray());

            var httpClient = httpClientFactory.CreateClient();

            var httpRequest = new HttpRequestMessage(HttpMethod.Put, $"{gitlabApiUrl}/{API_PATH}/{API_PATH_GROUPS}/{groupId}");

            httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", gitlabToken);

            httpRequest.Content = new StringContent(json, Encoding.UTF8, "application/json");

            var httpResponse = await httpClient.SendAsync(httpRequest, cancellationToken);

            if (!httpResponse.IsSuccessStatusCode)
            {
                throw await GetGitLabServiceExceptionAsync(httpResponse, cancellationToken);
            }
        }

        public async Task<GitLabUserId?> GetUserAsync(AccountName username, CancellationToken cancellationToken = default)
        {
            var httpClient = httpClientFactory.CreateClient();

            var httpRequest = new HttpRequestMessage(HttpMethod.Get, $"{gitlabApiUrl}/{API_PATH}/{API_PATH_USERS}?username={username.Value}");

            httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", gitlabToken);

            var httpResponse = await httpClient.SendAsync(httpRequest, cancellationToken);

            if (httpResponse.IsSuccessStatusCode)
            {
                var responseStr = await httpResponse.Content.ReadAsStringAsync(cancellationToken);

                using JsonDocument document = JsonDocument.Parse(responseStr);

                foreach (var jsonElementUser in document.RootElement.EnumerateArray())
                {
                    if (jsonElementUser.TryGetProperty("username", out var jsonElementUsername))
                    {
                        var gitlabUsername = jsonElementUsername.GetString();

                        if (!string.IsNullOrEmpty(gitlabUsername) && gitlabUsername.Equals(username.Value, StringComparison.OrdinalIgnoreCase))
                        {
                            var userId = jsonElementUser.GetProperty("id").GetInt32();

                            return new GitLabUserId(userId);
                        }
                    }
                }
            }
            else
            {
                throw await GetGitLabServiceExceptionAsync(httpResponse, cancellationToken);
            }
                
            return null;
        }

        public async Task<GitLabUserId> CreateUserAsync(GitLabUser userData, CancellationToken cancellationToken = default)
        {
            using var stream = new MemoryStream();
            using var writer = new Utf8JsonWriter(stream);

            writer.WriteStartObject();
            writer.WriteString("username", userData.Username.ToString());
            writer.WriteString("name", userData.Name);
            writer.WriteString("email", userData.Email.ToString());
            writer.WriteBoolean("force_random_password", true);
            writer.WriteString("provider", "openid_connect");
            writer.WriteString("extern_uid", userData.Email.ToString());
            writer.WriteEndObject();
            writer.Flush();

            string json = Encoding.UTF8.GetString(stream.ToArray());

            var httpClient = httpClientFactory.CreateClient();

            var httpRequest = new HttpRequestMessage(HttpMethod.Post, $"{gitlabApiUrl}/{API_PATH}/{API_PATH_USERS}");

            httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", gitlabToken);

            httpRequest.Content = new StringContent(json, Encoding.UTF8, "application/json");

            var httpResponse = await httpClient.SendAsync(httpRequest, cancellationToken);

            if (httpResponse.IsSuccessStatusCode)
            {
                var responseStr = await httpResponse.Content.ReadAsStringAsync(cancellationToken);

                using JsonDocument document = JsonDocument.Parse(responseStr);

                return new(document.RootElement.GetProperty("id").GetInt32());
            }
            else
            {
                throw await GetGitLabServiceExceptionAsync(httpResponse, cancellationToken);
            }
        }

        public async Task UpdateUserAsync(GitLabUserId userId, GitLabUser userData, CancellationToken cancellationToken = default)
        {
            using var stream = new MemoryStream();
            using var writer = new Utf8JsonWriter(stream);

            writer.WriteStartObject();
            writer.WriteString("username", userData.Username.ToString());
            writer.WriteString("name", userData.Name);
            writer.WriteString("email", userData.Email.ToString());
            writer.WriteString("provider", "openid_connect");
            writer.WriteString("extern_uid", userData.Email.ToString());
            writer.WriteBoolean("skip_reconfirmation", true);
            writer.WriteEndObject();
            writer.Flush();

            string json = Encoding.UTF8.GetString(stream.ToArray());

            var httpClient = httpClientFactory.CreateClient();

            var httpRequest = new HttpRequestMessage(HttpMethod.Put, $"{gitlabApiUrl}/{API_PATH}/{API_PATH_USERS}/{userId}");

            httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", gitlabToken);

            httpRequest.Content = new StringContent(json, Encoding.UTF8, "application/json");

            var httpResponse = await httpClient.SendAsync(httpRequest, cancellationToken);

            if (!httpResponse.IsSuccessStatusCode)
            {
                throw await GetGitLabServiceExceptionAsync(httpResponse, cancellationToken);
            }
        }

        public async Task<IEnumerable<GitLabGroupMember>> GetGroupMembersAsync(GitLabGroupId groupId, CancellationToken cancellationToken = default)
        {
            var result = new List<GitLabGroupMember>();

            var httpClient = httpClientFactory.CreateClient();

            var httpRequest = new HttpRequestMessage(HttpMethod.Get, $"{gitlabApiUrl}/{API_PATH}/{API_PATH_GROUPS}/{groupId}/{API_PATH_MEMBERS}");

            httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", gitlabToken);

            var httpResponse = await httpClient.SendAsync(httpRequest, cancellationToken);

            if (httpResponse.IsSuccessStatusCode)
            {
                var responseStr = await httpResponse.Content.ReadAsStringAsync(cancellationToken);

                using JsonDocument document = JsonDocument.Parse(responseStr);

                if (document.RootElement.ValueKind == JsonValueKind.Array)
                {
                    foreach (var jsonElement in document.RootElement.EnumerateArray())
                    {
                        var userId = jsonElement.GetProperty("id").GetInt32();
                        var accessLevel = jsonElement.GetProperty("access_level").GetInt32();

                        result.Add(new GitLabGroupMember(new GitLabUserId(userId), GitLabAccessLevel.Load(accessLevel)));
                    }
                }
            }
            else
            {
                throw await GetGitLabServiceExceptionAsync(httpResponse, cancellationToken);
            }

            return result;
        }

        public async Task CreateGroupMemberAsync(GitLabGroupId groupId, GitLabUserId userId, GitLabAccessLevel accessLevel, CancellationToken cancellationToken = default)
        {
            using var stream = new MemoryStream();
            using var writer = new Utf8JsonWriter(stream);

            writer.WriteStartObject();
            writer.WriteNumber("user_id", userId.Value);
            writer.WriteNumber("access_level", GitLabAccessLevel.Save(accessLevel));
            writer.WriteEndObject();
            writer.Flush();

            string json = Encoding.UTF8.GetString(stream.ToArray());

            var httpClient = httpClientFactory.CreateClient();

            var httpRequest = new HttpRequestMessage(HttpMethod.Post, $"{gitlabApiUrl}/{API_PATH}/{API_PATH_GROUPS}/{groupId}/{API_PATH_MEMBERS}");

            httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", gitlabToken);

            httpRequest.Content = new StringContent(json, Encoding.UTF8, "application/json");

            var httpResponse = await httpClient.SendAsync(httpRequest, cancellationToken);

            if (!httpResponse.IsSuccessStatusCode)
            {
                throw await GetGitLabServiceExceptionAsync(httpResponse, cancellationToken);
            }
        }

        public async Task UpdateGroupMemberAsync(GitLabGroupId groupId, GitLabUserId userId, GitLabAccessLevel accessLevel, CancellationToken cancellationToken = default)
        {
            var httpClient = httpClientFactory.CreateClient();

            var httpRequest = new HttpRequestMessage(HttpMethod.Put, $"{gitlabApiUrl}/{API_PATH}/{API_PATH_GROUPS}/{groupId}/{API_PATH_MEMBERS}/{userId}?access_level={accessLevel}");

            httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", gitlabToken);

            var httpResponse = await httpClient.SendAsync(httpRequest, cancellationToken);

            if (!httpResponse.IsSuccessStatusCode)
            {
                throw await GetGitLabServiceExceptionAsync(httpResponse, cancellationToken);
            }
        }

        public async Task DeleteGroupMemberAsync(GitLabGroupId groupId, GitLabUserId userId, CancellationToken cancellationToken = default)
        {
            var httpClient = httpClientFactory.CreateClient();

            var httpRequest = new HttpRequestMessage(HttpMethod.Delete, $"{gitlabApiUrl}/{API_PATH}/{API_PATH_GROUPS}/{groupId}/{API_PATH_MEMBERS}/{userId}");

            httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", gitlabToken);

            var httpResponse = await httpClient.SendAsync(httpRequest, cancellationToken);

            if (!httpResponse.IsSuccessStatusCode)
            {
                throw await GetGitLabServiceExceptionAsync(httpResponse, cancellationToken);
            }
        }

        private static async Task<Exception> GetGitLabServiceExceptionAsync(HttpResponseMessage httpResponse, CancellationToken cancellationToken = default)
        {
            var responseStr = await httpResponse.Content.ReadAsStringAsync(cancellationToken);

            throw new ApplicationException($"При обращении к API GitLab произошла ошибка\nКод ответа HTTP: {httpResponse.StatusCode}\nОтвет сервера: {responseStr}\n");
        }
    }
}
