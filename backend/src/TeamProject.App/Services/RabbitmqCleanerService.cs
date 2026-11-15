using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;
using TeamProject.Platform.Settings;

namespace TeamProject.App.Services
{
    public class RabbitmqCleanerService(IRabbitSettings settings, IHttpClientFactory httpClientFactory)
    {
        public record CleanReport(List<string> QueueNames, List<string> ExchangeNames);

        public async Task<CleanReport> GetUnusedAsync(int daysIdle, CancellationToken cancellationToken = default)
        {
            var httpClient = PrepareHttpClient();

            var vhost = Uri.EscapeDataString(settings.VirtualHost);

            var queues = await GetAsync<List<RabbitQueue>>(httpClient, $"/api/queues/{vhost}", cancellationToken);
            var exchanges = await GetAsync<List<RabbitExchange>>(httpClient, $"/api/exchanges/{vhost}", cancellationToken);

            var now = DateTime.UtcNow;
            var deletedQueues = new List<string>();
            var deletedExchanges = new List<string>();

            foreach (var queue in queues.Where(q => ShouldDeleteQueue(q, daysIdle, now)))
            {
                deletedQueues.Add(queue.Name);
            }

            foreach (var exchange in exchanges)
            {
                if (await ShouldDeleteExchange(httpClient, vhost, exchange, cancellationToken))
                {
                    deletedExchanges.Add(exchange.Name);
                }
            }

            return new CleanReport(deletedQueues, deletedExchanges);
        }

        public async Task CleanAsync(int daysIdle, CancellationToken cancellationToken)
        {
            var httpClient = PrepareHttpClient();

            var unused = await GetUnusedAsync(daysIdle, cancellationToken);

            var vhost = Uri.EscapeDataString(settings.VirtualHost);

            foreach (var queueName in unused.QueueNames)
            {
                await httpClient.DeleteAsync($"/api/queues/{vhost}/{Uri.EscapeDataString(queueName)}", cancellationToken);
            }

            foreach (var exchangeName in unused.ExchangeNames)
            {
                await httpClient.DeleteAsync($"/api/exchanges/{vhost}/{Uri.EscapeDataString(exchangeName)}", cancellationToken);
            }
        }

        private HttpClient PrepareHttpClient()
        {
            var httpClient = httpClientFactory.CreateClient();

            httpClient.BaseAddress = new Uri($"http://{settings.Host}:{settings.Port}");
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(System.Text.Encoding.ASCII.GetBytes($"{settings.Username}:{settings.Password}")));

            return httpClient;
        }

        private static bool ShouldDeleteQueue(RabbitQueue q, int daysIdle, DateTime now)
        {
            if (q.Consumers > 0 || q.Messages > 0)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(q.IdleSince))
            {
                return false;
            }

            if (DateTime.TryParse(q.IdleSince, out var idle))
            {
                return (now - idle).TotalDays >= daysIdle;
            }

            return false;
        }

        private static async Task<bool> ShouldDeleteExchange(HttpClient httpClient, string vhost, RabbitExchange ex, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(ex.Name))
            {
                return false; // internal exchange without name
            }

            if (ex.Name.StartsWith("amq."))
            {
                return false;
            }

            if (ex.Internal)
            {
                return false;
            }

            // Проверяем, есть ли связи этого exchange с другими exchange или queue
            var bindings = await GetAsync<List<RabbitBinding>>(httpClient, $"/api/exchanges/{vhost}/{Uri.EscapeDataString(ex.Name)}/bindings/source", cancellationToken);

            return bindings.Count == 0;
        }

        private static async Task<T> GetAsync<T>(HttpClient httpClient, string url, CancellationToken cancellationToken)
        {
            var httpResponse = await httpClient.GetAsync(url, cancellationToken);

            httpResponse.EnsureSuccessStatusCode();

            var json = await httpResponse.Content.ReadAsStringAsync(cancellationToken);

            return JsonSerializer.Deserialize<T>(json, jsonSerializerOptions)!;
        }

        // RabbitMQ Management API DTOs
        private record RabbitQueue
        {
            [JsonPropertyName("name")]
            public string Name { get; init; } = null!;

            [JsonPropertyName("consumers")]
            public int Consumers { get; init; }

            [JsonPropertyName("messages")]
            public int Messages { get; init; }

            [JsonPropertyName("idle_since")]
            public string? IdleSince { get; init; }
        };

        private record RabbitExchange
        {
            [JsonPropertyName("name")]
            public string Name { get; init; } = null!;

            [JsonPropertyName("type")]
            public string Type { get; init; } = null!;

            [JsonPropertyName("internal")]
            public bool Internal { get; init; }

            [JsonPropertyName("bindings_count")]
            public int BindingsCount { get; init; }
        }

        private record RabbitBinding
        {
            [JsonPropertyName("source")]
            public string Source { get; init; } = null!;

            [JsonPropertyName("destination")]
            public string Destination { get; init; } = null!;

            [JsonPropertyName("destination_type")]
            public string DestinationType { get; init; } = null!;
        }

        private readonly static JsonSerializerOptions jsonSerializerOptions = new()
        {
            PropertyNameCaseInsensitive = true,
        };
    }
}
