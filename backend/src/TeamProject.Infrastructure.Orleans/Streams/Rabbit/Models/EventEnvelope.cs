namespace TeamProject.Infrastructure.Orleans.Streams.Rabbit.Models
{
    /// <summary>
    /// Транспортный конверт для событий одного типа
    /// </summary>
    internal record EventEnvelope(string EventType, string JsonPayload)
    {
        public string StreamNamespace { get; set; } = string.Empty;

        public string StreamKeyType { get; set; } = string.Empty;

        public string StreamKeyValue { get; set; } = string.Empty;

        public long SequenceNumber { get; set; }
    };
}
