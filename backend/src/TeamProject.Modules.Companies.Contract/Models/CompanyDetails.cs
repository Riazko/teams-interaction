using TeamProject.Domain.ValueObjects.Organization;

namespace TeamProject.Modules.Companies.Contract.Models
{
    /// <summary>
    /// Сведения об организации
    /// </summary>
    /// <param name="Id">Идентификатор</param>
    /// <param name="Inn">ИНН</param>
    /// <param name="DisplayedName">Отображаемое название</param>
    public record CompanyDetails(OrganizationId Id, INN Inn, OrganizationName DisplayedName);
}
