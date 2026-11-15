using System.Text.Json;
using TeamProject.Integrations.Schedule.Contract.Models;
using TeamProject.Integrations.Schedule.Models;

namespace TeamProject.Integrations.Schedule.Parsers
{
    internal static class TeacherScheduleParser
    {
        public static IEnumerable<ITeacherScheduleEvent> Parse(string json)
        {
            using JsonDocument document = JsonDocument.Parse(json);

            var events = new List<TeacherScheduleEvent>();

            if (document.RootElement.ValueKind == JsonValueKind.Array)
            {
                foreach (var jsonElement in document.RootElement.EnumerateArray())
                {
                    events.Add(new TeacherScheduleEvent(ParseEventId(jsonElement), ParseDisciplineTitle(jsonElement), ParseEventDate(jsonElement), ParseBeginTime(jsonElement), ParseEndTime(jsonElement)));
                }
            }

            return events;
        }

        private static long ParseEventId(JsonElement jsonElement) => jsonElement.GetProperty("id").GetInt64();

        private static string ParseDisciplineTitle(JsonElement jsonElement) => jsonElement.GetProperty("title").GetString() ?? string.Empty;

        private static DateOnly ParseEventDate(JsonElement jsonElement) => DateOnly.FromDateTime(jsonElement.GetProperty("date").GetDateTime());

        private static TimeOnly ParseBeginTime(JsonElement jsonElement) => ParseTimeOnly(jsonElement.GetProperty("timeBegin"));

        private static TimeOnly ParseEndTime(JsonElement jsonElement) => ParseTimeOnly(jsonElement.GetProperty("timeEnd"));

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
