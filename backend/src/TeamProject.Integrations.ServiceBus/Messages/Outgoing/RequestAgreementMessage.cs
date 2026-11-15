using System.Text.Json;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Integrations.ServiceBus.Implementation;

namespace TeamProject.Integrations.ServiceBus.Messages.Outgoing
{
    internal class RequestAgreementMessage(InstanceId instanceId, ProjectId projectId, InstanceNumber instanceNumber)
    {
        private const string ENTITY = "ProjectInstanceSite";
        private const string ACTION = "AgreementRequest";

        public ServiceBusOutgoingMessage GetOutgoingMessage(string channel)
        {
            using var stream = new MemoryStream();
            using var writer = new Utf8JsonWriter(stream);

            writer.WriteStartObject();
            writer.WriteString("instanceId", instanceId.Value);
            writer.WriteNumber("projectId", projectId.Value);
            writer.WriteNumber("instanceNumber", instanceNumber.Value);
            writer.WriteEndObject();
            writer.Flush();

            return new ServiceBusOutgoingMessage(channel, ENTITY, ACTION, stream.ToUtf8String());
        }
    }
}
