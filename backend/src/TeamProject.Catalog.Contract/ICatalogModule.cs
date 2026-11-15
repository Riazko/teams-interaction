using TeamProject.Catalog.Contract.Models;
using TeamProject.Domain.ValueObjects.Period;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.Catalog.Contract
{
    public interface ICatalogModule
    {
        /// <summary>
        /// Полностью обновить элемент каталога
        /// </summary>
        Task UpdateAsync(CatalogItemDTO data, CancellationToken cancellationToken = default);

        /// <summary>
        /// Обновить поле "Активен" у элемента каталога
        /// </summary>
        Task UpdateIsActiveAsync(InstanceId id, bool isActive, CancellationToken cancellationToken = default);

        /// <summary>
        /// Обновить поле "Название проекта" у элемента каталога
        /// </summary>
        Task UpdateProjectTitleAsync(InstanceId id, string projectTitle, CancellationToken cancellationToken = default);

        /// <summary>
        /// Какая то хрень
        /// </summary>
        [Obsolete("Переделать!")]
        Task<IEnumerable<UserProjectRole>> GetUserProjectsAsync(EduPeriod eduPeriod, UserGuid userId, string personName, CancellationToken cancellationToken = default);
    }
}
