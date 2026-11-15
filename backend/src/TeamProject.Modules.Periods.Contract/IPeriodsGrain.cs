using Orleans.Concurrency;
using System.Collections.ObjectModel;
using TeamProject.Domain.ValueObjects.Period;

namespace TeamProject.Modules.Periods.Contract
{
    [Alias("Periods")]
    public interface IPeriodsGrain : IGrainWithGuidKey
    {
        /// <summary>
        /// Получить все доступные для выбора отчетные периоды
        /// </summary>
        [ReadOnly]
        Task<ReadOnlyCollection<EduPeriod>> GetAvailablePeriodsAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Получить текущий отчетный период
        /// </summary>
        [ReadOnly]
        Task<EduPeriod> GetCurrentPeriodAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Создать период
        /// </summary>
        Task CreateAsync(EduYear eduYear, EduTerm eduTerm, CancellationToken cancellationToken = default);

        /// <summary>
        /// Удалить период
        /// </summary>
        Task DeleteAsync(EduYear eduYear, EduTerm eduTerm, CancellationToken cancellationToken = default);

        /// <summary>
        /// Назначить период текущим
        /// </summary>
        Task SetCurrentAsync(EduYear eduYear, EduTerm eduTerm, CancellationToken cancellationToken = default);
    }
}
