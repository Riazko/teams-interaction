using Microsoft.Extensions.Configuration;

namespace TeamProject.Infrastructure.Configuration.Extensions
{
    internal static class ConfigurationExtensions
    {
        public static string LoadStringConfiguration(this IConfiguration configuration, string serviceTitle, string varName)
        {
            return configuration[varName] ?? throw new ApplicationException($"Не найдена переменная окружения [{varName}] для сервиса [{serviceTitle}]");
        }

        public static ushort LoadUshortConfiguration(this IConfiguration configuration, string serviceTitle, string varName)
        {
            var strValue = configuration[varName] ?? throw new ApplicationException($"Не найдена переменная окружения [{varName}] для сервиса [{serviceTitle}]");

            if (ushort.TryParse(strValue, out var value))
            {
                return value;
            }

            throw new ArgumentException($"Переменная окружения [{varName}] для сервиса [{serviceTitle}] имеет некорректное значение");
        }

        public static bool LoadBoolConfiguration(this IConfiguration configuration, string serviceTitle, string varName)
        {
            return configuration[varName] == "true";
        }
    }
}
