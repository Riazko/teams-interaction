using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using TeamProject.Platform.FeatureFlags;

namespace TeamProject.Presentation.Consumer.Implementation
{
    internal class ServiceBusConsumer(
        IServiceBusConsumerSettings settings,
        IFeatureFlags featureFlags,
        ILogger<ServiceBusConsumer> logger,
        IHostApplicationLifetime lifetime,
        IServiceProvider serviceProvider,
        ServiceBusActiveClient activeClient) : BackgroundService
    {
        private readonly TimeSpan STARTING_DELAY = TimeSpan.FromSeconds(10);
        private readonly TimeSpan POLLING_DELAY = TimeSpan.FromSeconds(5);

        private Type? lastExceptionType = null;
        private string? lastExceptionMessage = null;
        private int lastExceptionCounter = 0;

        protected override async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            // Создаем TaskCompletionSource, который завершится, когда хост полностью запустится
            var hostStartedTcs = new TaskCompletionSource();

            // Регистрируем коллбек на событие полной готовности приложения (включая силос Orleans)
            using var registration = lifetime.ApplicationStarted.Register(hostStartedTcs.SetResult);

            logger.LogInformation("Consumer для сервиса lk-connect ожидает запуска...");

            // Ждем либо полной готовности, либо отмены старта приложения
            await Task.WhenAny(hostStartedTcs.Task, Task.Delay(Timeout.Infinite, cancellationToken));

            if (cancellationToken.IsCancellationRequested)
            {
                return;
            }

            await Task.Delay(STARTING_DELAY, cancellationToken);

            logger.LogInformation("Запуск Consumer для сервиса lk-connect");

            while (!cancellationToken.IsCancellationRequested)
            {
                if (!await featureFlags.IsEnabledAsync("lk-connect-receiver", cancellationToken))
                {
                    await Task.Delay(POLLING_DELAY, cancellationToken);
                    continue;
                }

                foreach (var channel in settings.Channels)
                {
                    try
                    {
                        var message = await activeClient.ReceiveAsync(channel, cancellationToken);

                        if (message is null)
                        {
                            await Task.Delay(POLLING_DELAY, cancellationToken);
                            continue;
                        }

                        using var scope = serviceProvider.CreateScope();

                        var subscriptions = scope.ServiceProvider.GetServices<IServiceBusConsumerSubscription>();

                        var subscription = subscriptions.FirstOrDefault(s => s.Entity.Equals(message.Entity) && s.Action.Equals(message.Action));

                        var success = false;
                        string? response = null;

                        if (subscription is not null)
                        {
                            try
                            {
                                success = await subscription.HandleAsync(message.Payload, cancellationToken);

                                logger.LogInformation("Пакет #{id} ({entity}/{action}): {result}", message.Id, message.Entity, message.Action, success ? "обработан" : "не обработан из-за возникшей ошибки");
                            }
                            catch (Exception ex)
                            {
                                response = ex.Message;

                                logger.LogError(ex, "Пакет #{id} ({entity}/{action}): критическая ошибка при попытке обработки", message.Id, message.Entity, message.Action);
                            }
                        }
                        else
                        {
                            success = true; // То, что пакет игнорируется - не повод помечать его как ошибку
                            response = "Неподдерживаемый тип пакета";

                            logger.LogWarning("Пакет #{id} ({entity}/{action}): игнорирован, его обработка не реализована", message.Id, message.Entity, message.Action);
                        }

                        await activeClient.AckReceivedMessage(channel, message.Id, success, response, cancellationToken);

                        PollingSuccessful();
                    }
                    catch (Exception ex)
                    {
                        PollingFailed(ex);

                        await Task.Delay(POLLING_DELAY, cancellationToken);
                    }
                }
            }
        }

        private void PollingSuccessful()
        {
            if (lastExceptionType is not null)
            {
                if (0 < lastExceptionCounter)
                {
                    logger.LogWarning("Работа клиента lk-connect восстановлена, ошибка [{Type}] повторялась еще {Count} раз", lastExceptionType.Name, lastExceptionCounter);
                }
                else
                {
                    logger.LogInformation("Работа клиента lk-connect восстановлена");
                }

                lastExceptionType = null;
                lastExceptionMessage = null;
                lastExceptionCounter = 0;
            }
        }

        private void PollingFailed(Exception ex)
        {
            Type currentType = ex.GetType();

            if (currentType == lastExceptionType && ex.Message == lastExceptionMessage)
            {
                lastExceptionCounter++;

                if (lastExceptionCounter % 10000 == 0)
                {
                    logger.LogWarning("Ошибка при опросе lk-connect [{Type}] продолжается (кол-во повторений: {Count}, сообщение: {Message})", currentType.Name, lastExceptionCounter, ex.Message);
                }
            }
            else
            {
                if (lastExceptionType is not null && 0 < lastExceptionCounter)
                {
                    logger.LogWarning("Тип ошибки при опросе lk-connect изменился, предыдущая ошибка [{Type}] повторялась {Count} раз", lastExceptionType.Name, lastExceptionCounter);
                }

                logger.LogError(ex, "Ошибка при опросе lk-connect [{Type}], сообщение: {Message}", currentType, ex.Message);

                lastExceptionType = currentType;
                lastExceptionMessage = ex.Message;
                lastExceptionCounter = 0;
            }
        }
    }
}
