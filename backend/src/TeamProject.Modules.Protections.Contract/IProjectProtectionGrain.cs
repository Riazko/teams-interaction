using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Protections.Contract.Models;
using TeamProject.Modules.Users.Contract.Models;

namespace TeamProject.Modules.Protections.Contract
{
    public interface IProjectProtectionGrain : IGrainWithGuidKey
    {
        /// <summary>
        /// Создана?
        /// </summary>
        Task<bool> ExistsAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Получить сведения о защите проекта
        /// </summary>
        Task<ProjectProtection> GetDetailsAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Назначить защиту проекта
        /// </summary>
        Task CreateAsync(
            UserGuid creatorId,
            DateOnly date,
            TimeRange timeRange,
            bool online,
            string location,
            string? comment,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Обновить сведения о защите проекта
        /// </summary>
        Task UpdateAsync(
            DateOnly date,
            TimeRange timeRange,
            bool online,
            string location,
            string? comment,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Получить сведения о пользователе, создавшем защиту проекта
        /// </summary>
        Task<IPersonDetails> GetCreatorAsync(CancellationToken cancellationToken = default);
    }
}
