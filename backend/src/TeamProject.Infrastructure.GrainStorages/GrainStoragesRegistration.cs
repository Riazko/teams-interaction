using Microsoft.Extensions.DependencyInjection;
using Orleans.Storage;

namespace TeamProject.Infrastructure.GrainStorages
{
    public static class GrainStoragesRegistration
    {
        public static ISiloBuilder AddCustomRelationalStorages(this ISiloBuilder siloBuilder)
        {
            var services = siloBuilder.Services;
            var assembly = typeof(GrainStoragesRegistration).Assembly;

            var storageTypes = assembly
                .GetTypes()
                .Where(t => t.GetInterfaces().Contains(typeof(IGrainStorage)));

            foreach (var storageType in storageTypes)
            {
                var stateType = storageType.GetGenericArguments()[0];

                // Имя провайдера == имя класса стейта
                string providerName = stateType.Name;

                // Регистрация в Orleans как Named Storage Provider
                services.AddKeyedSingleton(providerName, (sp, key) =>
                {
                    return (IGrainStorage)ActivatorUtilities.CreateInstance(sp, storageType);
                });
            }

            return siloBuilder;
        }
    }
}