using System.Text.Json;

namespace JsonWriterExtensions
{
    public readonly struct JsonObjectScope(Utf8JsonWriter writer) : IDisposable
    {
        public void Dispose()
        {
            writer.WriteEndObject();
        }
    }
}
