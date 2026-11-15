using System.Text;
using System.Text.Json;

namespace TeamProject.Presentation.Consumer.Implementation.Messages
{
    internal class IncomingMessage
    {
        private IncomingMessage() { }

        public long Id { get; private init; }

        public string Entity { get; private init; } = null!;

        public string Action { get; private init; } = null!;

        public string SerializationType { get; private init; } = null!;

        public string Payload { get; private init; } = null!;

        public static IncomingMessage Parse(string message)
        {
            using JsonDocument document = JsonDocument.Parse(message);

            var id = document.RootElement.GetProperty("id").GetInt64();
            var entity = document.RootElement.GetProperty("entity").GetString() ?? string.Empty;
            var action = document.RootElement.GetProperty("action").GetString() ?? string.Empty;
            var serializationType = document.RootElement.GetProperty("dataType").GetString() ?? string.Empty;

            if (!serializationType.Equals("json", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException($"Unsupported payload format [{serializationType}]");
            }

            var payload = document.RootElement.GetProperty("data").GetString() ?? string.Empty;

            var instance = new IncomingMessage()
            {
                Id = id,
                Entity = entity,
                Action = action,
                SerializationType = serializationType,
                Payload = Encoding.UTF8.GetString(Convert.FromBase64String(payload)),
            };

            return instance;
        }
    }
}
