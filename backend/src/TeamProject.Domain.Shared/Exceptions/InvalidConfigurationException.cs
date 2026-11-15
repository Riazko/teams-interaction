namespace TeamProject.Domain.Shared.Exceptions
{
    /// <summary>
    /// Исключение при отсутствующем либо недопустимом параметре конфигурации
    /// </summary>
    /// <param name="message">Сообщение с подробным описанием проблемы</param>
    public class InvalidConfigurationException(string message) : Exception(message)
    {
    }
}
