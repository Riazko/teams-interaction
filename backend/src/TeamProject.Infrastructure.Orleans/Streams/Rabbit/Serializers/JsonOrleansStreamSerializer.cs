using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace TeamProject.Infrastructure.Orleans.Streams.Rabbit.Serializers
{
    internal static class JsonOrleansStreamSerializer
    {
        private static readonly JsonSerializerOptions jsonSerializerOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = false,
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
            IncludeFields = true,
            PropertyNameCaseInsensitive = false,
        };

        public static string Serialize<T>(T value)
        {
            return JsonSerializer.Serialize(value, typeof(T), jsonSerializerOptions);
        }

        public static T Deserialize<T>(string value)
        {
            return JsonSerializer.Deserialize<T>(value, jsonSerializerOptions) ?? throw new JsonOrleansStreamSerializerException($"Failed to deserialize to {typeof(T)}");
        }

        public static object Deserialize(string value, Type type)
        {
            return JsonSerializer.Deserialize(value, type, jsonSerializerOptions) ?? throw new JsonOrleansStreamSerializerException($"Failed to deserialize to {type}");
        }
    }
}
