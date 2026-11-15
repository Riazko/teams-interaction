using TeamProject.Infrastructure.FileStorage;

namespace TeamProject.Infrastructure.Configuration.Implementation
{
    internal class FilesystemStorageSettings : IFilesystemStorageSettings
    {
        public string BaseUrl { get; set; } = null!;

        public string RootPath { get; set; } = null!;
    }
}
