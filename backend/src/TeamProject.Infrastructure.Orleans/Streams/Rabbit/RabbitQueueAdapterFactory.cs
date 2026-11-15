using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Orleans.Configuration;
using Orleans.Providers.Streams.Common;
using Orleans.Streams;
using RabbitMQ.Client;

namespace TeamProject.Infrastructure.Orleans.Streams.Rabbit
{
    public class RabbitQueueAdapterFactory : IQueueAdapterFactory
    {
        private readonly string providerName;
        private readonly ConnectionFactory connectionFactory;
        private readonly HashRingBasedStreamQueueMapper streamQueueMapper;
        private readonly SimpleQueueAdapterCache queueAdapterCache;

        private readonly HashRingStreamQueueMapperOptions streamQueueMapperOptions = new()
        {
            TotalQueueCount = 1,
        };

        private readonly SimpleQueueCacheOptions simpleQueueCacheOptions = new()
        {
            CacheSize = 1000,
        };

        public static RabbitQueueAdapterFactory Create(IServiceProvider services, string name)
        {
            // КРИТИЧЕСКИ ВАЖНО: Достаем именованные опции по имени провайдера стримов
            var optionsMonitor = services.GetRequiredService<IOptionsMonitor<RabbitConnectionOptions>>();
            var options = optionsMonitor.Get(name);

            var loggerFactory = services.GetRequiredService<ILoggerFactory>();

            return new RabbitQueueAdapterFactory(name, options, loggerFactory);
        }

        private RabbitQueueAdapterFactory(string providerName, RabbitConnectionOptions rabbitMqOptions, ILoggerFactory loggerFactory)
        {
            this.providerName = providerName;

            // Маппер распределяет стримы по очередям
            streamQueueMapper = new HashRingBasedStreamQueueMapper(streamQueueMapperOptions, providerName);

            queueAdapterCache = new SimpleQueueAdapterCache(simpleQueueCacheOptions, providerName, loggerFactory);

            connectionFactory = new()
            {
                HostName = rabbitMqOptions.Host,
                Port = rabbitMqOptions.Port,
                VirtualHost = rabbitMqOptions.VirtualHost,
                UserName = rabbitMqOptions.Username,
                Password = rabbitMqOptions.Password,
                AutomaticRecoveryEnabled = true,
                TopologyRecoveryEnabled = true,
            };
        }

        public async Task<IQueueAdapter> CreateAdapter()
        {
            var connection = await connectionFactory.CreateConnectionAsync();

            return new RabbitQueueAdapter(providerName, connection, streamQueueMapper);
        }

        public Task<IStreamFailureHandler> GetDeliveryFailureHandler(QueueId queueId)
        {
            return Task.FromResult<IStreamFailureHandler>(new NoOpStreamDeliveryFailureHandler());
        }

        public IQueueAdapterCache GetQueueAdapterCache() => queueAdapterCache;

        public IStreamQueueMapper GetStreamQueueMapper() => streamQueueMapper;
    }
}
