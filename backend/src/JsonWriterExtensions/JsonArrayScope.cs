using System.Text.Json;

namespace JsonWriterExtensions
{
    public readonly struct JsonArrayScope(Utf8JsonWriter writer) : IDisposable
    {
        public void Dispose()
        {
            writer.WriteEndArray();
        }
    }
}
