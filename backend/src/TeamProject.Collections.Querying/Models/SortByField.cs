namespace TeamProject.Collections.Querying.Models
{
    /// <summary>
    /// Настройка сортировки коллекции по заданному полю данных
    /// </summary>
    public record SortByField(string Field, bool IsDescending = false)
    {
        public bool IsAscending => !IsDescending;
    }
}
