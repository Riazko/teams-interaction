using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Grains.Contract.Features.Iterations.Models;

namespace TeamProject.Grains.Contract.Features.Iterations
{
    public interface IIterationsGrain : IGrainWithGuidKey
    {
        /// <summary>
        /// Получить итерации экземпляра проекта
        /// </summary>
        Task<IEnumerable<Iteration>> GetAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Создать итерацию
        /// </summary>
        Task CreateAsync(Iteration iteration, CancellationToken cancellationToken = default);

        /// <summary>
        /// Изменить итерацию
        /// </summary>
        Task UpdateAsync(Iteration iteration, CancellationToken cancellationToken = default);

        /// <summary>
        /// Удалить итерацию
        /// </summary>
        Task DeleteAsync(IterationId id, CancellationToken cancellationToken = default);
    }
}
