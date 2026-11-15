using Orleans.Streams;
using RabbitMQ.Client;
using TeamProject.Infrastructure.Orleans.Streams.Rabbit.Utils;

namespace TeamProject.Infrastructure.Orleans.Streams.Rabbit
{
    public class RabbitQueueAdapterReceiver(IConnection connection, QueueId queueId) : IQueueAdapterReceiver
    {
        private readonly string queueName = queueId.GetRabbitMqQueueName();

        private IChannel? channel; // RabbitMQ Channel

        public async Task Initialize(TimeSpan timeout)
        {
            channel = await connection.CreateChannelAsync();

            await channel.QueueDeclareAsync(queue: queueName, durable: true, exclusive: false, autoDelete: false);
        }

        public async Task<IList<IBatchContainer>> GetQueueMessagesAsync(int maxCount)
        {
            if (channel is null)
            {
                throw new RabbitQueueAdapterException("Failed to get queue messages: RabbitMQ channel is null");
            }

            var messages = new List<IBatchContainer>();

            for (int i = 0; i < maxCount; i++)
            {
                var result = await channel.BasicGetAsync(queue: queueName, autoAck: false);

                if (result is not null)
                {
                    messages.Add(RabbitBatchContainer.Create(result));
                }
            }

            return messages;
        }

        public async Task MessagesDeliveredAsync(IList<IBatchContainer> messages)
        {
            if (channel is null)
            {
                throw new RabbitQueueAdapterException("Failed to ack queue messages: RabbitMQ channel is null");
            }

            foreach (var container in messages.Cast<RabbitBatchContainer>())
            {
                await channel.BasicAckAsync(container.GetDeliveryTag(), multiple: false);
            }
        }

        public async Task Shutdown(TimeSpan timeout)
        {
            if (channel is not null)
            {
                await channel.CloseAsync();
                await channel.DisposeAsync();
            }
        }
    }
}
