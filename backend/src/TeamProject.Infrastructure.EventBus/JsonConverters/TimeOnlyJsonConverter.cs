using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace TeamProject.Infrastructure.EventBus.JsonConverters
{
    internal class TimeOnlyJsonConverter : JsonConverter<TimeOnly>
    {
        private readonly string timeFormat = "HH:mm:ss";

        public override TimeOnly Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            string? strValue = reader.GetString();

            if (strValue == null)
            {
                throw new NullReferenceException();
            }

            return TimeOnly.ParseExact(strValue, timeFormat, CultureInfo.InvariantCulture);
        }

        public override void Write(Utf8JsonWriter writer, TimeOnly value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString(timeFormat, CultureInfo.InvariantCulture));
        }
    }
}
