using TeamProject.Domain.Shared.Modularity;

namespace TeamProject.App.Configuration.ServiceCollectionExtensions
{
    internal static class AppModuleRegistrar
    {
        /// <summary>
        /// Регистрация и конфигурирование модулей
        /// </summary>
        public static IServiceCollection RegisterModule<TModule>(this IServiceCollection services)
            where TModule : class, IModule, new()
        {
            var module = new TModule();

            module.Register(services);

            // сохраняем список модулей для следующего этапа (по запросу IEnumerable<IModule> из DI можно получить все зарегистрированные реализации интерфейса IModule)
            services.AddSingleton<IModule>(sp => module);

            return services;
        }
    }
}
