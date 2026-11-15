using GuidVersion7;
using System.Text;

namespace TeamProject.Integrations.ServiceBus.Implementation
{
    internal record ServiceBusOutboxMessage
    {
        public ServiceBusOutboxMessage(ServiceBusOutgoingMessage message)
        {
            Id = GuidFactory.CreateVersion7();
            Channel = message.Channel;
            Entity = message.Entity;
            Action = message.Action;
            Payload = message.JsonPayload;
        }

        public ServiceBusOutboxMessage(Guid id, string channel, string entity, string action, string payload)
        {
            Id = id;
            Channel = channel;
            Entity = entity;
            Action = action;
            Payload = payload;
        }

        public Guid Id { get; init; }

        public string Channel { get; init; }

        public string Entity { get; init; }

        public string Action { get; init; }

        public string Payload { get; init; }

        public string GetBase64SerializedPayload()
        {
            return Convert.ToBase64String(Encoding.UTF8.GetBytes(Payload));
        }
    }
}
