using System.Text;
using System.Text.Json;

namespace TeamProject.Presentation.Consumer.Implementation.Messages
{
    internal class AckMessage(bool Success, string? Message = null)
    {
        public string Serialize()
        {
            using var stream = new MemoryStream();
            using var writer = new Utf8JsonWriter(stream);

            writer.WriteStartObject();
            writer.WriteString("status", Success ? "SUCCESS" : "ERROR");

            if (!string.IsNullOrWhiteSpace(Message))
            {
                writer.WriteString("payload", Message);
            }

            writer.WriteEndObject();
            writer.Flush();

            return Encoding.UTF8.GetString(stream.ToArray());
        }
    }
}
