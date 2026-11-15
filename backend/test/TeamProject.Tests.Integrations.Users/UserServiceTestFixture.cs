using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Orleans.Serialization;
using Orleans.TestingHost;
using System.Text.Json;
using System.Text.Json.Serialization;
using TeamProject.Integrations.Users;
using TeamProject.Platform.DotEnvFile;

namespace TeamProject.Tests.Integrations.Users
{
    public class UserServiceTestFixture : IDisposable, IAsyncLifetime
    {
        public IServiceProvider ServiceProvider { get; }

        public InProcessTestCluster Cluster { get; private set; }

        public UserServiceTestFixture()
        {
            try
            {
                DotEnvFileLoader.LoadDotEnvFile();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error loading .env: {ex.Message}");
                Environment.Exit(1);
            }

            var configuration = new ConfigurationBuilder()
                .AddEnvironmentVariables() // не забываем устанавливать вручную пакет Microsoft.Extensions.Configuration.EnvironmentVariables, иначе этот метод недоступен
                .Build();

            var services = new ServiceCollection();

            services.UseUserService(options =>
            {
                var baseUrl = configuration.GetValue<string>("LK_USER_URL") ?? throw new NullReferenceException("LK_USER_URL is not set");
                var username = configuration.GetValue<string>("LK_USER_USERNAME") ?? throw new NullReferenceException("LK_USER_USERNAME is not set");
                var password = configuration.GetValue<string>("LK_USER_PASSWORD") ?? throw new NullReferenceException("LK_USER_PASSWORD is not set");

                options.SetBaseUrl(baseUrl);
                options.UseBasicAuth(username, password);

                var teacherServiceBaseUrl = configuration.GetValue<string>("USERS_HOST") ?? throw new NullReferenceException("USERS_HOST is not set");

                options.SetTeacherServiceBaseUrl(teacherServiceBaseUrl);
            });

            ServiceProvider = services.BuildServiceProvider();

            Cluster = new InProcessTestClusterBuilder()
                .ConfigureSilo((options, siloBuilder) =>
                {
                    siloBuilder.Services.AddSerializer(serializerBuilder =>
                    {
                        var jsonOptions = new JsonSerializerOptions
                        {
                            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                        };

                        serializerBuilder.AddJsonSerializer(type => type.Namespace is not null && type.Namespace.StartsWith("TeamProject"), jsonOptions);
                    });
                })
                .Build();
        }

        public void Dispose()
        {
            if (ServiceProvider is IDisposable disposable)
            {
                disposable.Dispose();
            }
        }

        public async ValueTask InitializeAsync()
        {
            await Cluster.DeployAsync();
        }

        public async ValueTask DisposeAsync()
        {
            await Cluster.StopAllSilosAsync();
            await Cluster.DisposeAsync();
        }
    }
}
