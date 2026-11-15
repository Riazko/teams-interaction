using Microsoft.Extensions.DependencyInjection;
using TeamProject.Shared;

namespace TeamProject.Module
{
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Зарегистрировать Endpoint
        /// </summary>
        public static IServiceCollection RegisterEndpoint<TEndpoint>(this IServiceCollection services)
            where TEndpoint : class, IEndpoint
        {
            services.AddTransient<IEndpoint, TEndpoint>();

            return services;
        }
    }
}
