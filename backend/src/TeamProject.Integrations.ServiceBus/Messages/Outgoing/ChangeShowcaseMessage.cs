using System.Text.Json;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Showcase;
using TeamProject.Integrations.ServiceBus.Implementation;

namespace TeamProject.Integrations.ServiceBus.Messages.Outgoing
{
    internal class ChangeShowcaseMessage(InstanceId instanceId, ShowcaseType showcaseType, bool published)
    {
        private const string ENTITY = "Showcase";
        private const string ACTION = "Change";

        public ServiceBusOutgoingMessage GetOutgoingMessage(string channel)
        {
            using var stream = new MemoryStream();
            using var writer = new Utf8JsonWriter(stream);

            writer.WriteStartObject();
            writer.WriteString("id", instanceId.ToString());
            writer.WriteString("type", SerializeShowcaseType(showcaseType));
            writer.WriteBoolean("published", published);
            writer.WriteEndObject();
            writer.Flush();

            return new ServiceBusOutgoingMessage(channel, ENTITY, ACTION, stream.ToUtf8String());
        }

        private static string SerializeShowcaseType(ShowcaseType showcaseType)
        {
            if (showcaseType == ShowcaseType.UnivercityShowcase)
            {
                return "urfu_portal";
            }

            if (showcaseType == ShowcaseType.EducationalProgramShowcase)
            {
                return "op_sites";
            }

            throw new ArgumentException("Unsupported showcase type", nameof(showcaseType));
        }
    }
}
