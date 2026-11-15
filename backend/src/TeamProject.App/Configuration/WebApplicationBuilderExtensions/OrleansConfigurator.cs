using Orleans.Dashboard;
using Orleans.Serialization;
using Orleans.Serialization.Cloning;
using Orleans.Serialization.Serializers;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using TeamProject.App.Customization;
using TeamProject.Domain.ValueObjects;
using TeamProject.Infrastructure.FeatureFlags;
using TeamProject.Infrastructure.Orleans.Serializers.ValueObject;
using TeamProject.Modules.Companies;
using TeamProject.Modules.Periods.Storage;
using TeamProject.Modules.Protections.Storage;
using TeamProject.Modules.Users;

namespace TeamProject.App.Configuration.WebApplicationBuilderExtensions
{
    internal static class OrleansConfigurator
    {
        public static WebApplicationBuilder ConfigureOrleans(this WebApplicationBuilder builder)
        {
            var combinedResolver = JsonTypeInfoResolver.Combine(
                ValueObjectsJsonContext.Default
            );

            builder.UseOrleans(siloBuilder =>
            {
                siloBuilder.Services
                    .AddSingleton<IGeneralizedCodec, ValueObjectOrleansCodec>()
                    .AddSingleton<IGeneralizedCopier, ValueObjectOrleansCodec>()
                    .AddSingleton<ITypeFilter, ValueObjectOrleansCodec>()
                    .AddSingleton<ILifecycleParticipant<ISiloLifecycle>, SchedulerSiloLifecycleParticipant>();

                siloBuilder.Services.AddSerializer(serializerBuilder =>
                {
                    var jsonOptions = new JsonSerializerOptions
                    {
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                    };

                    serializerBuilder.AddJsonSerializer(type => type.Namespace is not null && type.Namespace.StartsWith("TeamProject"), jsonOptions);
                });

                siloBuilder.UseLocalhostClustering();

                siloBuilder
                    .AddCompaniesModuleStorage()
                    .AddFeatureFlagsStorage()
                    .AddPeriodsGrainStorage()
                    .AddProjectProtectionGrainStorage()
                    .AddUsersModuleStorage();

                //siloBuilder.AddIncomingGrainCallFilter<OrleansPerformanceLoggingFilter>();

                //siloBuilder.AddPersistentStreams(StreamProviderName.DEFAULT, RabbitQueueAdapterFactory.Create, streamOptions =>
                //{
                //    streamOptions.Configure<RabbitConnectionOptions>(rabbitOptions =>
                //    {
                //        rabbitOptions.Configure(options =>
                //        {
                //            options.Host = builder.Configuration["RABBITMQ_HOST"] ?? throw new Exception("RabbitMQ host not configured");
                //            options.Port = ushort.Parse(builder.Configuration["RABBITMQ_PORT"] ?? throw new Exception("RabbitMQ port not configured"));
                //            options.VirtualHost = builder.Configuration["RABBITMQ_VIRTUAL_HOST"] ?? throw new Exception("RabbitMQ virtual host not configured");
                //            options.Username = builder.Configuration["RABBITMQ_USERNAME"] ?? throw new Exception("RabbitMQ username not configured");
                //            options.Password = builder.Configuration["RABBITMQ_PASSWORD"] ?? throw new Exception("RabbitMQ password not configured");
                //        });
                //    });
                //    streamOptions.Configure<StreamPubSubOptions>(pubSubOptions =>
                //    {
                //        pubSubOptions.Configure(options =>
                //        {
                //            options.PubSubType = StreamPubSubType.ImplicitOnly; // зато не требуется хранилища
                //        });
                //    });
                //});

                siloBuilder.AddDashboard(dashboardOptions =>
                {
                    dashboardOptions.HideTrace = true;
                });
            });

            return builder;
        }
    }
}
