using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using TeamProject.Integrations.Schedule.Contract;
using TeamProject.Integrations.Schedule.Contract.Models;
using TeamProject.Integrations.Schedule.Parsers;

namespace TeamProject.Integrations.Schedule
{
    internal class ScheduleService(IOptions<ScheduleServiceConfiguration> options, IHttpClientFactory httpClientFactory) : IScheduleService
    {
        private readonly string teacherScheduleBaseUrl = options.Value.GetTeacherScheduleBaseUrl();
        private readonly string studentScheduleBaseUrl = options.Value.GetStudentScheduleBaseUrl();
        private readonly string? studentScheduleAuth = options.Value.DoesStudentScheduleUseBasicAuth()
            ? Convert.ToBase64String(Encoding.UTF8.GetBytes($"{options.Value.GetStudentScheduleUsername()}:{options.Value.GetStudentSchedulePassword()}"))
            : null;

        private readonly string rabbitmqExchangeName = options.Value.GetScheduleRabbitmqExchangeName();
        private readonly string rabbitmqRoutingKey = options.Value.GetScheduleRabbitmqRoutingKey();

        private readonly ConnectionFactory rabbitmqConnectionFactory = new()
        {
            HostName = options.Value.GetScheduleRabbitmqHost(),
            Port = options.Value.GetScheduleRabbitmqPort(),
            VirtualHost = options.Value.GetScheduleRabbitmqVirtualHost(),
            UserName = options.Value.GetScheduleRabbitmqUsername(),
            Password = options.Value.GetScheduleRabbitmqPassword(),
        };

        public async Task<IEnumerable<ITeacherScheduleEvent>> GetTeacherEventsAsync(string teacherId, DateOnly date, CancellationToken cancellationToken)
        {
            return TeacherScheduleParser.Parse(await LoadTeacherScheduleEvents(teacherId, date, cancellationToken));
        }

        public async Task<IEnumerable<IStudentScheduleEvent>> GetStudentEventsAsync(string studentId, DateOnly date, CancellationToken cancellationToken)
        {
            return StudentScheduleParser.Parse(await LoadStudentScheduleEvents(studentId, date, cancellationToken));
        }

        public async Task PublishAsync(IScheduleEventRequest request, CancellationToken cancellationToken)
        {
            if (request is CreateScheduleEventRequest createRequest)
            {
                await PublishToRabbitMqAsync("Insert", Encoding.UTF8.GetBytes(JsonSerializer.Serialize(createRequest, jsonSerializerOptions)), cancellationToken);
            }
            else if (request is ChangeScheduleEventRequest changeRequest)
            {
                await PublishToRabbitMqAsync("Update", Encoding.UTF8.GetBytes(JsonSerializer.Serialize(changeRequest, jsonSerializerOptions)), cancellationToken);
            }
            else if (request is DeleteScheduleEventRequest deleteRequest)
            {
                await PublishToRabbitMqAsync("Delete", Encoding.UTF8.GetBytes(JsonSerializer.Serialize(deleteRequest, jsonSerializerOptions)), cancellationToken);
            }
        }

        private async Task<string> LoadTeacherScheduleEvents(string teacherId, DateOnly date, CancellationToken cancellationToken)
        {
            var httpClient = httpClientFactory.CreateClient();

            var httpRequest = new HttpRequestMessage(HttpMethod.Get, $"{teacherScheduleBaseUrl}/teachers/{teacherId}/events?date={date:yyyy-MM-dd}&group-by-event=true");

            var httpResponse = await httpClient.SendAsync(httpRequest, cancellationToken);

            if (!httpResponse.IsSuccessStatusCode)
            {
                throw new ScheduleServiceException($"Service returned HTTP {httpResponse.StatusCode} status code");
            }

            return await httpResponse.Content.ReadAsStringAsync(cancellationToken);
        }

        private async Task<string> LoadStudentScheduleEvents(string studentId, DateOnly date, CancellationToken cancellationToken)
        {
            var httpClient = httpClientFactory.CreateClient();

            var httpRequest = new HttpRequestMessage(HttpMethod.Get, $"{studentScheduleBaseUrl}/api/booking?student_id={studentId}&event_date={date:yyyy-MM-dd}");

            if (!string.IsNullOrEmpty(studentScheduleAuth))
            {
                httpRequest.Headers.Add("Authorization", $"Basic {studentScheduleAuth}");
            }

            var httpResponse = await httpClient.SendAsync(httpRequest, cancellationToken);

            if (!httpResponse.IsSuccessStatusCode)
            {
                throw new ScheduleServiceException($"Service returned HTTP {httpResponse.StatusCode} status code");
            }

            return await httpResponse.Content.ReadAsStringAsync(cancellationToken);
        }

        private async Task PublishToRabbitMqAsync(string action, byte[] messageBodyBytes, CancellationToken cancellationToken)
        {
            var connection = await rabbitmqConnectionFactory.CreateConnectionAsync(cancellationToken);
            var channel = await connection.CreateChannelAsync(null, cancellationToken);

            var props = new BasicProperties
            {
                ContentType = "application/json",
                DeliveryMode = DeliveryModes.Persistent,
                Headers = new Dictionary<string, object?>
            {
                { "action", action },
            }
            };

            await channel.BasicPublishAsync(rabbitmqExchangeName, rabbitmqRoutingKey, true, props, messageBodyBytes, cancellationToken);

            await channel.CloseAsync(cancellationToken);
            await connection.CloseAsync(cancellationToken);
        }

        private readonly JsonSerializerOptions jsonSerializerOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic),
        };
    }
}
