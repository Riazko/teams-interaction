using System.Text.Json;
using TeamProject.Domain.ValueObjects.Student;
using TeamProject.Integrations.ServiceBus.Implementation;

namespace TeamProject.Integrations.ServiceBus.Messages.Outgoing
{
    internal class CreateCertificateMessage(StudentId studentId)
    {
        private const string ENTITY = "Certificate";
        private const string ACTION = "Create";

        public ServiceBusOutgoingMessage GetOutgoingMessage(string channel)
        {
            using var stream = new MemoryStream();
            using var writer = new Utf8JsonWriter(stream);

            writer.WriteStartObject();
            writer.WriteString("studentId", studentId.Value);
            writer.WriteEndObject();
            writer.Flush();

            return new ServiceBusOutgoingMessage(channel, ENTITY, ACTION, stream.ToUtf8String());
        }
    }
}
