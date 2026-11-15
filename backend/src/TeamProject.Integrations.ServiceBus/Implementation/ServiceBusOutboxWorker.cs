using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace TeamProject.Integrations.ServiceBus.Implementation
{
    internal class ServiceBusOutboxWorker(
        IHostApplicationLifetime lifetime,
        ServiceBusOutbox outbox,
        ServiceBusTransport transport,
        ILogger<ServiceBusOutboxWorker> logger) : BackgroundService
    {
        private readonly TimeSpan STARTING_DELAY = TimeSpan.FromSeconds(10);
        private readonly TimeSpan DELAY_ON_SEND_ERROR = TimeSpan.FromSeconds(30);

        private long retriesCounter = 0;
        private bool criticalError = false;

        private const string THIS_SERVICE_NAME = "Publisher для сервиса lk-connect";

        protected override async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            var hostStartedTcs = new TaskCompletionSource();

            logger.LogInformation("{ThisServiceName} ожидает запуска...", THIS_SERVICE_NAME);

            using var registration = lifetime.ApplicationStarted.Register(hostStartedTcs.SetResult);

            // Ждем либо полной готовности, либо отмены старта приложения
            await Task.WhenAny(hostStartedTcs.Task, Task.Delay(Timeout.Infinite, cancellationToken));

            if (cancellationToken.IsCancellationRequested)
            {
                return;
            }

            await Task.Delay(STARTING_DELAY, cancellationToken);

            logger.LogInformation("Запуск {ThisServiceName}", THIS_SERVICE_NAME);

            try
            {
                await outbox.InitializeAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                logger.LogCritical(ex, "Не удалось выполнить инициализацию, {ThisServiceName} остановлен", THIS_SERVICE_NAME);
                return;
            }

            while (await outbox.Reader.WaitToReadAsync(cancellationToken))
            {
                while (outbox.Reader.TryRead(out var message))
                {
                    try
                    {
                        await ProcessOneMessage(message, cancellationToken);
                        criticalError = false;
                    }
                    catch (Exception ex)
                    {
                        if (!criticalError)
                        {
                            logger.LogCritical(ex, "Критическая ошибка при обработке сообщения #{MessageId} (текст ошибки: {Message})", message.Id, ex.Message);
                        }
                    }
                }
            }
        }

        private async Task ProcessOneMessage(ServiceBusOutboxMessage message, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            bool isSent = false;

            while (!isSent)
            {
                try
                {
                    var packageId = await transport.SendAsync(message, cancellationToken);
                    await outbox.AckAsync(message.Id, packageId, cancellationToken);

                    logger.LogInformation("Сообщение [{MessageId}] успешно отправлено ({Entity}/{Action}, ID пакета: {PackageId})", message.Id, message.Entity, message.Action, packageId);

                    isSent = true;
                    retriesCounter = 0;
                }
                catch (OperationCanceledException)
                {
                    logger.LogInformation("{ThisServiceName} остановлен. Сообщение [{MessageId}] будет обработано после перезапуска", THIS_SERVICE_NAME, message.Id);
                    throw;
                }
                catch (Exception ex)
                {
                    if (retriesCounter == 0)
                    {
                        logger.LogError(ex, "Ошибка при отправке сообщения [{MessageId}] (текст ошибки: {Error})", message.Id, ex.Message);
                    }
                    else if (retriesCounter % 1000 == 0)
                    {
                        logger.LogWarning("Ошибка при отправке сообщения [{MessageId}] продолжается (кол-во повторений: {Retries}, текст ошибки: {Error})", message.Id, retriesCounter, ex.Message);
                    }

                    retriesCounter++;

                    await Task.Delay(DELAY_ON_SEND_ERROR, cancellationToken);
                }
            }
        }
    }
}
