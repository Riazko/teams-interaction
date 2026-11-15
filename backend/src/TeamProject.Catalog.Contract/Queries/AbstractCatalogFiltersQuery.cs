using TeamProject.Catalog.Contract.Queries.Enums;
using TeamProject.Domain.ValueObjects.EduProgram;
using TeamProject.Domain.ValueObjects.Period;

namespace TeamProject.Catalog.Contract.Queries
{
    /// <summary>
    /// Базовый класс для запроса с фильтрами к каталогу
    /// </summary>
    /// <param name="eduPeriod">Учебный период</param>
    /// <param name="projectInstanceStatus">Статус проекта</param>
    public abstract class AbstractCatalogFiltersQuery(EduPeriod eduPeriod, ProjectInstanceStatusFilter projectInstanceStatus)
    {
        /// <summary>
        /// Учебный период
        /// </summary>
        public EduPeriod EduPeriod { get; } = eduPeriod;

        /// <summary>
        /// Статус экземпляра проекта
        /// </summary>
        public ProjectInstanceStatusFilter ProjectInstanceStatus { get; } = projectInstanceStatus;

        /// <summary>
        /// Количество итераций
        /// </summary>
        public NumberOfIterationsFilter? NumberOfIterations { get; init; }

        /// <summary>
        /// Количество студентов-участников
        /// </summary>
        public NumberOfStudentsFilter? NumberOfStudents { get; init; }

        /// <summary>
        /// Показать только те проекты, в которых внешний куратор (куратор со стороны заказчика)
        /// </summary>
        public bool OnlyWithExternalCurator { get; init; }

        /// <summary>
        /// Показать только проекты без назначенного куратора
        /// </summary>
        public bool OnlyWithoutCurator { get; init; }

        /// <summary>
        /// ФИО куратора (костыльное решение для фильтра "Мои проекты")
        /// </summary>
        public string? CuratorFullName { get; init; }

        /// <summary>
        /// Показать только те проекты, в которых хотя бы одна тематическая группа выполняется по образовательной программе из заданного списка
        /// </summary>
        public IEnumerable<ProgramId> ProgramIds { get; init; } = [];

        /// <summary>
        /// Полнотекстовый поиск
        /// </summary>
        public string? SearchQuery { get; init; }
    }
}
