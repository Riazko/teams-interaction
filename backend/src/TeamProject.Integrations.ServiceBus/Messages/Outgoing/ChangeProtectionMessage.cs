using System.Text.Json;
using TeamProject.Domain.Events;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Integrations.ServiceBus.Implementation;

namespace TeamProject.Integrations.ServiceBus.Messages.Outgoing
{
    internal class ChangeProtectionMessage(
        InstanceId instanceId,
        string projectTitle,
        InstanceNumber instanceNumber,
        ProtectionChanged eventData,
        AccountName author,
        AccountName? teamlead,
        IEnumerable<AccountName> invitedUsers)
    {
        private const string ENTITY = "ProjectInstanceProtection";
        private const string ACTION = "Change";

        public ServiceBusOutgoingMessage GetOutgoingMessage(string channel)
        {
            using var stream = new MemoryStream();
            using var writer = new Utf8JsonWriter(stream);

            writer.WriteStartObject();
            writer.WriteString("instanceId", instanceId.ToString());
            writer.WriteString("projectTitle", projectTitle);
            writer.WriteNumber("instanceNumber", instanceNumber.Value);
            writer.WriteString("location", eventData.Location);
            writer.WriteString("protectionDate", eventData.Date.ToString("yyyy-MM-dd"));
            writer.WriteString("beginTime", eventData.TimeRange.Beginning.ToString("HH:mm:ss"));
            writer.WriteString("endTime", eventData.TimeRange.Ending.ToString("HH:mm:ss"));
            writer.WriteString("author", author.ToString());

            if (teamlead is not null)
            {
                writer.WriteString("teamlead", teamlead.ToString());
            }
            else
            {
                writer.WriteNull("teamlead");
            }

            writer.WriteStartArray("invites");

            foreach (var user in invitedUsers)
            {
                writer.WriteStringValue(user.ToString());
            }

            writer.WriteEndArray();
            writer.WriteEndObject();
            writer.Flush();

            return new ServiceBusOutgoingMessage(channel, ENTITY, ACTION, stream.ToUtf8String());
        }
    }
}
