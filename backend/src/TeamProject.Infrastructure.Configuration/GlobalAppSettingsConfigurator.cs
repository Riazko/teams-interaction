using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TeamProject.Infrastructure.Configuration.Extensions;

namespace TeamProject.Infrastructure.Configuration
{
    public static class GlobalAppSettingsConfigurator
    {
        /// <summary>
        /// Заполнить глобальные настройки приложения данными из переменных окружения
        /// </summary>
        public static void ConfigureAppSettings(IServiceCollection services, IConfiguration configuration)
        {
            var settings = new GlobalAppSettings()
                .ConfigureHosting(settings =>
                {
                    settings.ApiBaseUrl = configuration.LoadStringConfiguration("Web API", "BASE_URL");
                })
                .ConfigureKeyCloakConnection(settings =>
                {
                    settings.Issuer = configuration.LoadStringConfiguration("KeyCloak", "JWT_ISSUER");
                })
                .ConfigurePostgreSqlConnection(settings =>
                {
                    var serviceTitle = "PostgreSQL";

                    settings.Host = configuration.LoadStringConfiguration(serviceTitle, "DB_HOST");
                    settings.Port = configuration.LoadUshortConfiguration(serviceTitle, "DB_PORT");
                    settings.DatabaseName = configuration.LoadStringConfiguration(serviceTitle, "DB_NAME");
                    settings.Username = configuration.LoadStringConfiguration(serviceTitle, "DB_USERNAME");
                    settings.Password = configuration.LoadStringConfiguration(serviceTitle, "DB_PASSWORD");
                    settings.LogSqlQueries = configuration.LoadBoolConfiguration(serviceTitle, "SQL_LOG_ENABLED");
                })
                .ConfigureRabbitMqConnection(settings =>
                {
                    var serviceTitle = "RabbitMQ";

                    settings.Host = configuration.LoadStringConfiguration(serviceTitle, "RABBITMQ_HOST");
                    settings.Port = configuration.LoadUshortConfiguration(serviceTitle, "RABBITMQ_PORT");
                    settings.VirtualHost = configuration.LoadStringConfiguration(serviceTitle, "RABBITMQ_VIRTUAL_HOST");
                    settings.Username = configuration.LoadStringConfiguration(serviceTitle, "RABBITMQ_USERNAME");
                    settings.Password = configuration.LoadStringConfiguration(serviceTitle, "RABBITMQ_PASSWORD");
                })
                .ConfigureElasticSearchConnection(settings =>
                {
                    var serviceTitle = "ElasticSearch";

                    settings.BaseUrl = configuration.LoadStringConfiguration(serviceTitle, "ELASTIC_HOST");
                    settings.Username = configuration.LoadStringConfiguration(serviceTitle, "ELASTIC_USERNAME");
                    settings.Password = configuration.LoadStringConfiguration(serviceTitle, "ELASTIC_PASSWORD");
                })
                .ConfigureFilesystemStorage(settings =>
                {
                    var serviceTitle = "Файловое хранилище";

                    settings.BaseUrl = configuration.LoadStringConfiguration(serviceTitle, "BASE_URL");
                    settings.RootPath = configuration.LoadStringConfiguration(serviceTitle, "STORAGE_PATH");
                })
                .ConfigureServiceBusConsumer(settings =>
                {
                    var serviceTitle = "lk-connect";

                    settings.BaseUrl = configuration.LoadStringConfiguration(serviceTitle, "LK_CONNECT_URL");
                    settings.AuthKey = configuration.LoadStringConfiguration(serviceTitle, "LK_CONNECT_AUTH_KEY");

                    var incomingChannelNames = configuration.LoadStringConfiguration(serviceTitle, "LK_CONNECT_INCOMING_CHANNELS");

                    settings.Channels = incomingChannelNames.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                })
                .ConfigureServiceBusPublisher(settings =>
                {
                    var serviceTitle = "lk-connect";

                    settings.BaseUrl = configuration.LoadStringConfiguration(serviceTitle, "LK_CONNECT_URL");
                    settings.AuthKey = configuration.LoadStringConfiguration(serviceTitle, "LK_CONNECT_AUTH_KEY");

                    settings.SetPartnersChannelName(configuration.LoadStringConfiguration(serviceTitle, "LK_CONNECT_OUTGOING_CHANNEL_LKP"));
                    settings.SetCertificatesChannelName(configuration.LoadStringConfiguration(serviceTitle, "LK_CONNECT_OUTGOING_CHANNEL_CERT"));
                });

            services
                .AddSingleton(settings)
                .AddSingleton(sp => sp.GetRequiredService<GlobalAppSettings>().Hosting)
                .AddSingleton(sp => sp.GetRequiredService<GlobalAppSettings>().KeyCloak)
                .AddSingleton(sp => sp.GetRequiredService<GlobalAppSettings>().Postgres)
                .AddSingleton(sp => sp.GetRequiredService<GlobalAppSettings>().RabbitMq)
                .AddSingleton(sp => sp.GetRequiredService<GlobalAppSettings>().Elastic)
                .AddSingleton(sp => sp.GetRequiredService<GlobalAppSettings>().FilesystemStorage)
                .AddSingleton(sp => sp.GetRequiredService<GlobalAppSettings>().ServiceBusConsumer)
                .AddSingleton(sp => sp.GetRequiredService<GlobalAppSettings>().ServiceBusPublisher);
        }
    }
}
