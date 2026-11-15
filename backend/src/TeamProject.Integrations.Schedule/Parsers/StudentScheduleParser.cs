using System.Text;
using System.Text.Json;
using TeamProject.Integrations.Schedule.Contract.Models;
using TeamProject.Integrations.Schedule.Models;

namespace TeamProject.Integrations.Schedule.Parsers
{
    internal static class StudentScheduleParser
    {
        public static IEnumerable<IStudentScheduleEvent> Parse(string json)
        {
            var events = new List<IStudentScheduleEvent>();

            using JsonDocument document = JsonDocument.Parse(json);

            if (document.RootElement.ValueKind == JsonValueKind.Array)
            {
                foreach (var scheduleItemJsonElement in document.RootElement.EnumerateArray())
                {
                    events.Add(ParseOneScheduleEvent(scheduleItemJsonElement.GetProperty("event")));
                }
            }

            return events;
        }

        private static StudentScheduleEvent ParseOneScheduleEvent(JsonElement jsonElement)
        {
            return new StudentScheduleEvent(ParseEventId(jsonElement), ParseDisciplineTitle(jsonElement), ParseEventDate(jsonElement), ParseBeginTime(jsonElement), ParseEndTime(jsonElement));
        }

        private static string ParseEventId(JsonElement jsonElement)
        {
            try
            {
                return jsonElement.GetProperty("id").GetInt64().ToString();
            }
            catch
            {
                return jsonElement.GetProperty("id").GetString() ?? string.Empty;
            }
        }

        private static string ParseDisciplineTitle(JsonElement jsonElement)
        {
            var disciplineTitleStringBuilder = new StringBuilder();

            foreach (var disciplineTitleJsonElement in jsonElement.GetProperty("disciplines").EnumerateArray())
            {
                disciplineTitleStringBuilder.Append(disciplineTitleJsonElement.GetString());
            }

            return disciplineTitleStringBuilder.ToString();
        }

        private static DateOnly ParseEventDate(JsonElement jsonElement) => DateOnly.FromDateTime(jsonElement.GetProperty("event_date").GetDateTime());

        private static TimeOnly ParseBeginTime(JsonElement jsonElement) => ParseTimeOnly(jsonElement.GetProperty("begin_time"));

        private static TimeOnly ParseEndTime(JsonElement jsonElement) => ParseTimeOnly(jsonElement.GetProperty("end_time"));

        private static TimeOnly ParseTimeOnly(JsonElement jsonElement)
        {
            var strValue = jsonElement.GetString();

            if (string.IsNullOrEmpty(strValue))
            {
                throw new ArgumentException("Time string is null or empty");
            }

            var timeParts = strValue.Split(':');

            if (timeParts.Length < 2)
            {
                throw new ArgumentException("Invalid time string format");
            }

            if (int.TryParse(timeParts[0], out var hour) && int.TryParse(timeParts[1], out var minute))
            {
                return new TimeOnly(hour, minute);
            }

            throw new ArgumentException("Invalid time string format");
        }
    }
}
