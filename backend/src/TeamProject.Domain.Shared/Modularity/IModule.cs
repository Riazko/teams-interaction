using Microsoft.Extensions.DependencyInjection;

namespace TeamProject.Domain.Shared.Modularity
{
    /// <summary>
    /// Модуль приложения
    /// </summary>
    public interface IModule
    {
        /// <summary>
        /// Регистрация модуля
        /// </summary>
        public void Register(IServiceCollection services);
    }
}
