using Microsoft.Extensions.DependencyInjection;
using TeamProject.Platform.FileStorage;

namespace TeamProject.Infrastructure.FileStorage
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddFilesystemFileStorage(this IServiceCollection services)
        {
            services.AddSingleton<IFileStorage, FilesystemStorage>();

            return services;
        }
    }
}
