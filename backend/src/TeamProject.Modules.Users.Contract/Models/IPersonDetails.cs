using TeamProject.Domain.ValueObjects.GitLab;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.Modules.Users.Contract.Models
{
    /// <summary>
    /// Сведения о пользователе
    /// </summary>
    public interface IPersonDetails
    {
        /// <summary>
        /// Внутренний идентификатор пользователя
        /// </summary>
        int Id { get; }

        /// <summary>
        /// Идентификатор учетной записи
        /// </summary>
        UserGuid Guid { get; }

        /// <summary>
        /// Имя аккаунта учетной записи
        /// </summary>
        AccountName Account { get; }

        /// <summary>
        /// Фамилия, имя, отчество
        /// </summary>
        string FullName { get; }

        /// <summary>
        /// URL аватарки (или фотографии)
        /// </summary>
        Uri? AvatarUrl { get; }

        /// <summary>
        /// Контактный телефон для отображения на странице команды проекта
        /// </summary>
        PhoneNumber? PhoneNumber { get; }

        /// <summary>
        /// Контактный email для отображения на странице команды проекта
        /// </summary>
        EmailAddress? EmailAddress { get; }

        /// <summary>
        /// Нередактируемый email (из Active Directory для внутренних, из lk-reg для внешних)
        /// </summary>
        EmailAddress? ExternalEmailAddress { get; }

        /// <summary>
        /// Идентификатор преподавателя в системе РУНП
        /// </summary>
        TeacherKey? TeacherKey { get; }

        /// <summary>
        /// Идентификатор в системе GitLab
        /// </summary>
        GitLabUserId? GitLabId { get; }

        /// <summary>
        /// Особые разрешения
        /// </summary>
        UserPermissions Permissions { get; }

        /// <summary>
        /// Признак внешнего пользователя (партнера УрФУ)
        /// </summary>
        bool IsExternal { get; }
    }
}
