using EasyNetQ;
using EasyNetQ.Consumer;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Text;
using TeamProject.Shared.EventBus;

namespace TeamProject.Infrastructure.EventBus
{
    public static class ApplicationBuilderExtensions
    {
        public static async Task UseEventBusSubscriptions(this IApplicationBuilder app, CancellationToken cancellationToken = default)
        {
            var subscriptions = app.ApplicationServices.GetServices<IEventSubscription>();

            if (!subscriptions.Any())
            {
                return;
            }

            var logger = app.ApplicationServices.GetRequiredService<ILogger<EasyNetQEventBus>>();
            var bus = app.ApplicationServices.GetRequiredService<IBus>();
            var conventions = app.ApplicationServices.GetRequiredService<IConventions>();
            var serializer = app.ApplicationServices.GetRequiredService<ISerializer>();

            foreach (var subscription in subscriptions)
            {
                string exchangeName = conventions.ExchangeNamingConvention(subscription.EventType);
                string queueName = conventions.QueueNamingConvention(subscription.EventType, subscription.HandlerType.Name);

                var exchange = await bus.Advanced.ExchangeDeclareAsync(exchangeName, ExchangeType.Fanout, durable: true, autoDelete: false, cancellationToken: cancellationToken);

                var queue = await bus.Advanced.QueueDeclareAsync(queueName, durable: true, autoDelete: false, cancellationToken: cancellationToken);

                await bus.Advanced.BindAsync(exchange, queue, routingKey: string.Empty, cancellationToken);

                await bus.Advanced.ConsumeAsync(
                    queue: queue,
                    handler: async (body, properties, info, cToken) =>
                    {
                        var logPrefix = $"Подписка на событие [{subscription.EventType.Name} => {subscription.HandlerType.Name}]";

                        try
                        {
                            //logger.LogInformation("{prefix}: запуск обработчика", logPrefix);

                            var @event = serializer.BytesToMessage(subscription.EventType, body);

                            await subscription.HandleAsync(app.ApplicationServices, @event, cToken);
                        }
                        catch (Exception ex)
                        {
                            logger.LogError(ex, "{prefix}: ошибка", logPrefix);
                            logger.LogInformation("{prefix}: тело сообщения:\n{message}", logPrefix, Encoding.UTF8.GetString(body.ToArray()));
                        }

                        return AckStrategies.AckAsync;
                    },
                    configure: cfg =>
                    {
                        cfg.WithPrefetchCount(1);
                    });
            }
        }
    }
}
