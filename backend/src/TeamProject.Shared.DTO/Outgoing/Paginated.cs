namespace TeamProject.Shared.DTO.Outgoing
{
    /// <summary>
    /// Результат запроса заданной страницы данных
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="Items">Данные на странице</param>
    /// <param name="Total">Общее количество</param>
    public record Paginated<T>(IEnumerable<T> Items, int Total);
}
