using EasyNetQ;
using Microsoft.Extensions.Logging;
using Polly;
using Polly.Retry;
using RabbitMQ.Client.Exceptions;
using TeamProject.Shared.EventBus;

namespace TeamProject.Infrastructure.EventBus
{
    internal class EasyNetQEventBus : Shared.EventBus.IEventBus
    {
        private const int MAX_ATTEMPTS = 4;

        private readonly IBus bus;
        private readonly IConventions conventions;
        private readonly ILogger logger;
        private readonly AsyncRetryPolicy retryPolicy;

        public EasyNetQEventBus(IBus bus, IConventions conventions, ILogger<EasyNetQEventBus> logger)
        {
            this.bus = bus;
            this.conventions = conventions;
            this.logger = logger;

            retryPolicy = Policy
                // Повторять при ошибках недоступности RabbitMQ
                .Handle<BrokerUnreachableException>()

                // Или при внутренних сбоях библиотеки EasyNetQ
                .Or<EasyNetQException>()

                // Экспоненциальная задержка (2, 4, 8, 16)
                .WaitAndRetryAsync(MAX_ATTEMPTS, GetDelay, LogRetryAttempt);
        }

        private static TimeSpan GetDelay(int attempt)
        {
            return TimeSpan.FromSeconds(Math.Pow(2, attempt));
        }

        private void LogRetryAttempt(Exception exception, TimeSpan delay, int retryCount, Context context)
        {
            var exceptionName = exception.GetType().Name;
            var delayInSeconds = (int)Math.Round(delay.TotalSeconds, 0, MidpointRounding.ToZero);

            logger.LogWarning("Сбой при отправке сообщения в RabbitMQ ({exceptionName}). Попытка повтора {retryCount} через {delay}с.", exceptionName, retryCount, delayInSeconds);
        }

        public async Task PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken = default)
            where TEvent : class, IEvent
        {
            string exchangeName = conventions.ExchangeNamingConvention(@event.GetType());

            var message = new Message<TEvent>(@event);

            await retryPolicy.ExecuteAsync(async () =>
            {
                await bus.Advanced.ExchangeDeclareAsync(
                    exchange: exchangeName,
                    type: ExchangeType.Fanout,
                    durable: true,
                    autoDelete: false,
                    cancellationToken: cancellationToken);

                await bus.Advanced.PublishAsync(
                    exchange: exchangeName,
                    routingKey: string.Empty,
                    mandatory: false,
                    message: message,
                    cancellationToken: cancellationToken);
            });
        }
    }
}
