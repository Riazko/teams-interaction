using TeamProject.Domain.ValueObjects.Organization;

namespace TeamProject.Modules.Companies.Contract.Models
{
    public interface ICompany
    {
        /// <summary>
        /// Реальна ли сущность (т.е. хранится ли в БД?)
        /// </summary>
        Task<bool> ExistsAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Получить данные об организации
        /// </summary>
        Task<CompanyDetails> GetDetailsAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Обновить данные организации
        /// </summary>
        /// <param name="displayedName">Отображаемое название</param>
        /// <param name="inn">ИНН</param>
        Task UpdateAsync(OrganizationName displayedName, INN inn, CancellationToken cancellationToken = default);
    }
}
