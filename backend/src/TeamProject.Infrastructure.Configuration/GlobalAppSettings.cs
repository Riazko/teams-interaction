using TeamProject.Infrastructure.Auth;
using TeamProject.Infrastructure.Configuration.Implementation;
using TeamProject.Infrastructure.ElasticSearch;
using TeamProject.Infrastructure.FileStorage;
using TeamProject.Integrations.ServiceBus;
using TeamProject.Platform.Settings;
using TeamProject.Presentation.Consumer;

namespace TeamProject.Infrastructure.Configuration
{
    internal class GlobalAppSettings
    {
        private HostingSettings? hostingSettings;

        /// <summary>
        /// Настройки хостинга
        /// </summary>
        public IHostingSettings Hosting => hostingSettings ?? throw new ApplicationException("Настройки хостинга не указаны");

        /// <summary>
        /// Настроить хостинг
        /// </summary>
        public GlobalAppSettings ConfigureHosting(Action<HostingSettings> builder)
        {
            hostingSettings = new HostingSettings();

            builder(hostingSettings);

            return this;
        }

        private PostgresSettings? postgresSettings;

        /// <summary>
        /// Настройки подключения к PostgreSQL
        /// </summary>
        public IPostgresSettings Postgres => postgresSettings ?? throw new ApplicationException("Настройки подключения к PostgreSQL не указаны");

        /// <summary>
        /// Настроить подключение к PostgreSQL
        /// </summary>
        public GlobalAppSettings ConfigurePostgreSqlConnection(Action<PostgresSettings> builder)
        {
            postgresSettings = new PostgresSettings();

            builder(postgresSettings);

            return this;
        }

        private RabbitSettings? rabbitMqSettings;

        /// <summary>
        /// Настройки подключения к RabbitMQ
        /// </summary>
        public IRabbitSettings RabbitMq => rabbitMqSettings ?? throw new ApplicationException("Настройки подключения к RabbitMQ не указаны");

        /// <summary>
        /// Настроить подключение к RabbitMQ
        /// </summary>
        public GlobalAppSettings ConfigureRabbitMqConnection(Action<RabbitSettings> builder)
        {
            rabbitMqSettings = new RabbitSettings();

            builder(rabbitMqSettings);

            return this;
        }

        private ElasticSettings? elasticSettings;

        /// <summary>
        /// Настройки подключения к ElasticSearch
        /// </summary>
        public IElasticSettings Elastic => elasticSettings ?? throw new ApplicationException("Настройки подключения к ElasticSearch не указаны");

        /// <summary>
        /// Настроить подключение к ElasticSearch
        /// </summary>
        public GlobalAppSettings ConfigureElasticSearchConnection(Action<ElasticSettings> builder)
        {
            elasticSettings = new ElasticSettings();

            builder(elasticSettings);

            return this;
        }

        private KeyCloakSettings? keyCloakSettings;

        /// <summary>
        /// Настройки KeyCloak
        /// </summary>
        public IKeyCloakSettings KeyCloak => keyCloakSettings ?? throw new ApplicationException("Настройки KeyCloak не указаны");

        /// <summary>
        /// Настроить KeyCloak
        /// </summary>
        public GlobalAppSettings ConfigureKeyCloakConnection(Action<KeyCloakSettings> builder)
        {
            keyCloakSettings = new KeyCloakSettings();

            builder(keyCloakSettings);

            return this;
        }

        private FilesystemStorageSettings? filesystemStorageSettings;

        /// <summary>
        /// Настройки файловое хранилище
        /// </summary>
        public IFilesystemStorageSettings FilesystemStorage => filesystemStorageSettings ?? throw new ApplicationException("Настройки хранения файлов не указаны");

        /// <summary>
        /// Настроить файлового хранилища
        /// </summary>
        public GlobalAppSettings ConfigureFilesystemStorage(Action<FilesystemStorageSettings> builder)
        {
            filesystemStorageSettings = new FilesystemStorageSettings();

            builder(filesystemStorageSettings);

            return this;
        }

        private ServiceBusConsumerSettings? serviceBusConsumerSettings;

        /// <summary>
        /// Настроить consumer для lk-connect
        /// </summary>
        public IServiceBusConsumerSettings ServiceBusConsumer => serviceBusConsumerSettings ?? throw new ApplicationException("Настройки LkConnect не указаны");

        /// <summary>
        /// Настройки consumer для lk-connect
        /// </summary>
        public GlobalAppSettings ConfigureServiceBusConsumer(Action<ServiceBusConsumerSettings> builder)
        {
            serviceBusConsumerSettings = new ServiceBusConsumerSettings();

            builder(serviceBusConsumerSettings);

            return this;
        }

        private ServiceBusPublisherSettings? serviceBusPublisherSettings;

        /// <summary>
        /// Настроить publisher для lk-connect
        /// </summary>
        public IServiceBusPublisherSettings ServiceBusPublisher => serviceBusPublisherSettings ?? throw new ApplicationException("Настройки LkConnect не указаны");

        /// <summary>
        /// Настройки publisher для lk-connect
        /// </summary>
        public GlobalAppSettings ConfigureServiceBusPublisher(Action<ServiceBusPublisherSettings> builder)
        {
            serviceBusPublisherSettings = new ServiceBusPublisherSettings();

            builder(serviceBusPublisherSettings);

            return this;
        }
    }
}
