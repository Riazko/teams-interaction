using TeamProject.Catalog.Contract.Queries.Enums;
using TeamProject.Collections.Querying.Models;
using TeamProject.Domain.ValueObjects.Period;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.Catalog.Contract.Queries
{
    /// <summary>
    /// Запрос на получение каталога проектов
    /// </summary>
    /// <param name="eduPeriod">Учебный период</param>
    /// <param name="projectInstanceStatus">Статус проекта</param>
    public class GetCatalogQuery(EduPeriod eduPeriod, ProjectInstanceStatusFilter projectInstanceStatus) : AbstractCatalogFiltersQuery(eduPeriod, projectInstanceStatus)
    {
        /// <summary>
        /// Учитывать только те экземпляры проекта, к которым есть доступ у этого пользователя
        /// </summary>
        public UserGuid? OnlyForUserId { get; init; }

        /// <summary>
        /// Настройки пагинации
        /// </summary>
        public Pagination? Pagination { get; init; }

        /// <summary>
        /// Настройки сортировки
        /// </summary>
        public IEnumerable<SortByField> OrderBy { get; init; } = [];
    }
}
