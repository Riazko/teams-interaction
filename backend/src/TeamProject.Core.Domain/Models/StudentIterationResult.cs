namespace TeamProject.Core.Domain.Models
{
    /// <summary>
    /// Результат студента в итерации
    /// </summary>
    /// <param name="Score">Итоговый балл за итерацию</param>
    /// <param name="IsMutualScoreIgnored">Признак того, что были проигнорированы оценки от других студентов</param>
    public record StudentIterationResult(double Score, bool IsMutualScoreIgnored);
}
