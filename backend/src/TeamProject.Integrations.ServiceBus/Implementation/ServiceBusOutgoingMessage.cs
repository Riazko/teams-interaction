namespace TeamProject.Integrations.ServiceBus.Implementation
{
    internal record ServiceBusOutgoingMessage(string Channel, string Entity, string Action, string JsonPayload);
}
