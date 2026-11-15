using Orleans.Providers.Streams.Common;
using Orleans.Streams;
using RabbitMQ.Client;
using System.Text;
using TeamProject.Infrastructure.Orleans.Streams.Rabbit.Models;
using TeamProject.Infrastructure.Orleans.Streams.Rabbit.Serializers;
using TeamProject.Infrastructure.Orleans.Streams.Rabbit.Utils;

namespace TeamProject.Infrastructure.Orleans.Streams.Rabbit
{
    internal class RabbitQueueAdapter(string providerName, IConnection connection, IStreamQueueMapper streamQueueMapper) : IQueueAdapter, IAsyncDisposable
    {
        public string Name { get; } = providerName;

        public bool IsRewindable => false;

        public StreamProviderDirection Direction => StreamProviderDirection.ReadWrite;

        public IQueueAdapterReceiver CreateReceiver(QueueId queueId)
        {
            return new RabbitQueueAdapterReceiver(connection, queueId);
        }

        public async Task QueueMessageBatchAsync<T>(StreamId streamId, IEnumerable<T> events, StreamSequenceToken token, Dictionary<string, object> requestContext)
        {
            var timestamp = DateTimeOffset.UtcNow;
            var eventType = typeof(T);
            var queueId = streamQueueMapper.GetQueueForStream(streamId);
            var queueName = queueId.GetRabbitMqQueueName();
            var sequenceToken = token ?? new EventSequenceTokenV2(timestamp.Ticks); // по сведениям Google AI, параметр token в методе отправки QueueMessageBatchAsync обычно равен null

            using var channel = await connection.CreateChannelAsync();

            var basicProperties = new BasicProperties
            {
                ContentType = "application/json",
                DeliveryMode = DeliveryModes.Persistent,
                MessageId = sequenceToken.SequenceNumber.ToString(),
                Timestamp = new AmqpTimestamp(timestamp.ToUnixTimeSeconds()),
            };

            var streamKeyType = RequestContext.Get("keyType")?.ToString() ?? "string";

            var eventEnvelope = new EventEnvelope(eventType.ToString(), JsonOrleansStreamSerializer.Serialize(events))
            {
                StreamNamespace = streamId.GetNamespace() ?? string.Empty,
                StreamKeyType = streamKeyType,
                StreamKeyValue = streamId.GetKeyAsString(),
                SequenceNumber = sequenceToken.SequenceNumber,
            };

            var json = JsonOrleansStreamSerializer.Serialize(eventEnvelope);
            var body = Encoding.UTF8.GetBytes(json);

            await channel.QueueDeclareAsync(
                queue: queueName,
                durable: true,
                exclusive: false,
                autoDelete: false);

            await channel.BasicPublishAsync(
                exchange: string.Empty, // if the "exchange" parameter is not set, the message will be redirected ─-┐
                routingKey: queueName,  // to this queue ←─────────────────────────────────────────────────────────-┘
                mandatory: true,
                basicProperties: basicProperties,
                body: body);

            await channel.CloseAsync();
        }

        public async ValueTask DisposeAsync()
        {
            if (connection is not null)
            {
                await connection.CloseAsync();
                await connection.DisposeAsync();
            }
        }
    }
}
