using EasyNetQ;
using EasyNetQ.Serialization.SystemTextJson;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using TeamProject.Platform.Settings;

namespace TeamProject.Infrastructure.EventBus
{
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Использовать реализацию шины событий на базе RabbitMQ
        /// </summary>
        public static IServiceCollection AddEventBus(this IServiceCollection services)
        {
            var jsonSerializerOptions = new JsonSerializerOptions()
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true,
                Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
            };

            services.AddSingleton(sp =>
            {
                var logger = sp.GetRequiredService<ILogger<EasyNetQEventBus>>();

                return new AdvancedBusEventHandlers(
                    connected: (sender, args) =>
                    {
                        logger.LogInformation("Соединение с сервером RabbitMQ установлено");
                    },
                    disconnected: (sender, args) =>
                    {
                        logger.LogWarning("Соединение с сервером RabbitMQ потеряно!");
                    },
                    blocked: (sender, args) =>
                    {
                        logger.LogCritical("Сервер RabbitMQ заблокировал соединение ({reason})", args.Reason);
                    },
                    unblocked: (sender, args) =>
                    {
                        logger.LogInformation("Сервер RabbitMQ разблокировал соединение");
                    });
            });

            services
                .AddEasyNetQ(sp =>
                {
                    var logger = sp.GetRequiredService<ILogger<EasyNetQEventBus>>();
                    var server = sp.GetRequiredService<IRabbitSettings>();

                    var config = new ConnectionConfiguration
                    {
                        UserName = server.Username,
                        Password = server.Password,
                        VirtualHost = server.VirtualHost
                    };

                    config.Hosts.Add(new HostConfiguration(server.Host, server.Port));

                    return config;
                })
                .UseSystemTextJson();

            services.Replace(ServiceDescriptor.Singleton<IConventions, SnakeCaseConventions>());
            services.Replace(ServiceDescriptor.Singleton<ISerializer>(sp => new SystemTextJsonSerializer(jsonSerializerOptions)));

            services.AddSingleton<Shared.EventBus.IEventBus, EasyNetQEventBus>();

            return services;
        }
    }
}
