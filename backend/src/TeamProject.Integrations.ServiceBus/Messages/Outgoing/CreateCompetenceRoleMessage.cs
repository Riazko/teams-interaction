using System.Text.Json;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Integrations.ServiceBus.Implementation;

namespace TeamProject.Integrations.ServiceBus.Messages.Outgoing
{
    internal class CreateCompetenceRoleMessage(ThematicGroupId thematicGroupId, string roleName)
    {
        private const string ENTITY = "CompetenceRole";
        private const string ACTION = "Create";

        public ServiceBusOutgoingMessage GetOutgoingMessage(string channel)
        {
            using var stream = new MemoryStream();
            using var writer = new Utf8JsonWriter(stream);

            writer.WriteStartObject();
            writer.WriteNumber("program", thematicGroupId.Value);
            writer.WriteString("compet_role", roleName);
            writer.WriteEndObject();
            writer.Flush();

            return new ServiceBusOutgoingMessage(channel, ENTITY, ACTION, stream.ToUtf8String());
        }
    }
}
