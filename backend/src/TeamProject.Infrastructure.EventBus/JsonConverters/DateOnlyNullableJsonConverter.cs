using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace TeamProject.Infrastructure.EventBus.JsonConverters
{
    internal class DateOnlyNullableJsonConverter : JsonConverter<DateOnly?>
    {
        private readonly string dateFormat = "yyyy-MM-dd";

        public override DateOnly? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            string? strValue = reader.GetString();

            if (strValue == null)
            {
                return null;
            }

            var date = DateOnly.ParseExact(strValue, dateFormat, CultureInfo.InvariantCulture);

            if (DateTime.Now.Year + 10 < date.Year)
            {
                throw new ArgumentException("Invalid year");
            }

            return date;
        }

        public override void Write(Utf8JsonWriter writer, DateOnly? value, JsonSerializerOptions options)
        {
            if (value.HasValue)
            {
                writer.WriteStringValue(value.Value.ToString(dateFormat, CultureInfo.InvariantCulture));
            }
            else
            {
                writer.WriteNullValue();
            }
        }
    }
}
