using TeamProject.Platform.DotEnvFile;

namespace TeamProject.App.Configuration.WebApplicationBuilderExtensions
{
    public static class EnvVarLoader
    {
        /// <summary>
        /// Загрузить настройки из переменных окружения
        /// </summary>
        /// <remarks>
        /// Также проверяется наличие файла .env в каталоге с исполняемым файлом приложения,<br />
        /// и при его наличии переменные окружения считываются из него
        /// </remarks>
        public static WebApplicationBuilder LoadEnvironmentVariables(this WebApplicationBuilder builder)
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

            builder.Configuration.AddEnvironmentVariables();

            return builder;
        }
    }
}
