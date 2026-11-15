namespace TeamProject.Domain.Shared.Exceptions
{
    /// <summary>
    /// Запрошенная сущность отсутствует
    /// </summary>
    /// <param name="message"></param>
    public sealed class EntityDoesNotExistException(string message) : Exception(message)
    {
    }
}
