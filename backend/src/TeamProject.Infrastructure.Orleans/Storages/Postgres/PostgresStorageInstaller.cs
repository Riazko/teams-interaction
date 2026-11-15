using Microsoft.Extensions.DependencyInjection;
using Orleans.Storage;
using TeamProject.Infrastructure.Orleans.Storages.Postgres.Configurator;

namespace TeamProject.Infrastructure.Orleans.Storages.Postgres
{
    public static class PostgresStorageInstaller
    {
        /// <summary>
        /// Зарегистрировать реализацию хранилища состояния "зерен" на базе Postgres
        /// </summary>
        /// <param name="storageName">
        /// Имя хранилища (указывается вторым аргументом атрибута [PersistentState])
        /// </param>
        public static ISiloBuilder AddPostgresGrainStateStorage(this ISiloBuilder builder, string storageName)
        {
            builder.ConfigureServices(services =>
            {
                services.AddSingleton<IGrainScanner>(_ =>
                {
                    var scanner = new ReflectionGrainScanner();

                    scanner.Scan();

                    return scanner;
                });

                services.AddKeyedSingleton<IGrainStorage>(storageName, (sp, key) =>
                {
                    return ActivatorUtilities.CreateInstance<PostgresStorage>(sp, storageName);
                });

                services.AddSingleton(sp =>
                {
                    if (sp.GetRequiredKeyedService<IGrainStorage>(storageName) is ILifecycleParticipant<ISiloLifecycle> lifecycleParticipant)
                    {
                        return lifecycleParticipant;
                    }
                    else
                    {
                        throw new InvalidOperationException("The storage must implement the ILifecycleParticipant<ISiloLifecycle> interface");
                    }
                });

                services.AddSingleton(sp => sp.GetRequiredKeyedService<PostgresStorage>(storageName));
            });

            return builder;
        }
    }
}
