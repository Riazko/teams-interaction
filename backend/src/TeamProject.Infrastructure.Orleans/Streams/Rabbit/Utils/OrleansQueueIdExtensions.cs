using CaseConverter;
using Orleans.Streams;

namespace TeamProject.Infrastructure.Orleans.Streams.Rabbit.Utils
{
    internal static class OrleansQueueIdExtensions
    {
        /// <summary>
        /// Получить имя очереди в RabbitMQ
        /// </summary>
        public static string GetRabbitMqQueueName(this QueueId queueId)
        {
            return $"{queueId.GetStringNamePrefix().ToSnakeCase()}_{queueId.GetNumericId()}";
        }
    }
}
