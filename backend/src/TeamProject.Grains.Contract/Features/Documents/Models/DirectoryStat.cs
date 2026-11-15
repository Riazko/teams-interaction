namespace TeamProject.Grains.Contract.Features.Documents.Models
{
    /// <summary>
    /// Статистика виртуальной папки
    /// </summary>
    /// <param name="TotalFiles">Количество файлов</param>
    /// <param name="TotalSizeInBytes">Общий размер файлов в байтах</param>
    [GenerateSerializer]
    public record DirectoryStat([property: Id(0)] int TotalFiles, [property: Id(1)] long TotalSizeInBytes);
}
