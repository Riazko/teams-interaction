using Orleans.Providers.Streams.Common;
using Orleans.Streams;
using RabbitMQ.Client;
using System.Text;
using TeamProject.Infrastructure.Orleans.Streams.Rabbit.Models;
using TeamProject.Infrastructure.Orleans.Streams.Rabbit.Serializers;

namespace TeamProject.Infrastructure.Orleans.Streams.Rabbit
{
    [GenerateSerializer]
    public class RabbitBatchContainer : IBatchContainer
    {
        private RabbitBatchContainer(StreamId streamId, EventSequenceTokenV2 sequenceToken, IEnumerable<object> events, ulong deliveryTag)
        {
            this.streamId = streamId;
            this.sequenceToken = sequenceToken;
            this.events = events;
            this.deliveryTag = deliveryTag;
        }

        [Id(0)]
        private readonly StreamId streamId;

        [Id(1)]
        private readonly EventSequenceTokenV2 sequenceToken;

        [Id(2)]
        private readonly IEnumerable<object> events;

        [Id(3)]
        private readonly ulong deliveryTag;

        #region IBatchContainer

        // Реализация IBatchContainer

        public StreamId StreamId => streamId;

        public StreamSequenceToken SequenceToken => sequenceToken;

        public bool ImportRequestContext() => false;

        public IEnumerable<Tuple<T, StreamSequenceToken>> GetEvents<T>() => events.OfType<T>().Select((item, index) => Tuple.Create(item, sequenceToken.CreateSequenceTokenForEvent(index) as StreamSequenceToken));

        #endregion

        /// <summary>
        /// Получить DeliveryTag исходного сообщения RabbitMQ
        /// </summary>
        public ulong GetDeliveryTag() => deliveryTag;

        /// <summary>
        /// Создать на основе полученного сообщения RabbitMQ
        /// </summary>
        public static RabbitBatchContainer Create(BasicGetResult basicGetResult)
        {
            var envelope = JsonOrleansStreamSerializer.Deserialize<EventEnvelope>(Encoding.UTF8.GetString(basicGetResult.Body.Span))
                ?? throw new InvalidOperationException("Не удалось десериализовать транспортный конверт с событиями");

            var eventType = envelope.EventType.GetType(); // тут было преобразование имени типа в сам тип

            var eventsType = typeof(List<>).MakeGenericType(eventType);

            var streamId = envelope.StreamKeyType switch
            {
                "long" => StreamId.Create(envelope.StreamNamespace, long.Parse(envelope.StreamKeyValue)),
                "guid" => StreamId.Create(envelope.StreamNamespace, Guid.Parse(envelope.StreamKeyValue)),
                _ => StreamId.Create(envelope.StreamNamespace, envelope.StreamKeyValue),
            };

            var sequenceToken = new EventSequenceTokenV2(envelope.SequenceNumber);

            var events = (IEnumerable<object>)JsonOrleansStreamSerializer.Deserialize(envelope.JsonPayload, eventsType);

            return new(streamId, sequenceToken, events!, basicGetResult.DeliveryTag);
        }
    }
}
