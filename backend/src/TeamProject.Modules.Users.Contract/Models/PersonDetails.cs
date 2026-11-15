using TeamProject.Domain.ValueObjects.GitLab;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.Modules.Users.Contract.Models
{
    /// <summary>
    /// Сведения о персоне
    /// </summary>
    /// <param name="Id">Идентификатор (внутренний, служеюное поле, целочисленный счетчик)</param>
    /// <param name="Guid">Единый идентификатор пользователя</param>
    /// <param name="Account">Имя учетной записи. Для внешних пользователей совпадает с <paramref name="Guid"/></param>
    /// <param name="FullName">ФИО</param>
    /// <param name="AvatarUrl">URL аватарки (фотографии)</param>
    /// <param name="PhoneNumber">Контактный номер телефона</param>
    /// <param name="EmailAddress">Контактный адрес email</param>
    /// <param name="ExternalEmailAddress">Импортируемый нередактируемый адрес email, указанный при регистрации</param>
    /// <param name="TeacherKey">Код преподавателя РУНП-БРС</param>
    /// <param name="GitLabId">Идентификатор пользователя GitLab</param>
    /// <param name="Permissions">Глобальные разрешения в системе</param>
    /// <param name="IsExternal">Признак внешнего пользователя</param>
    public record PersonDetails(
        int Id,
        UserGuid Guid,
        AccountName Account,
        string FullName,
        Uri? AvatarUrl,
        PhoneNumber? PhoneNumber,
        EmailAddress? EmailAddress,
        EmailAddress? ExternalEmailAddress,
        TeacherKey? TeacherKey,
        GitLabUserId? GitLabId,
        UserPermissions Permissions,
        bool IsExternal) : IPersonDetails;
}
