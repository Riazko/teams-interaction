using TeamProject.Domain.ValueObjects.GitLab;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Users.Contract.Models;

namespace TeamProject.Modules.Users.Grains.Person
{
    /// <summary>
    /// Персона, привязанная к идентификатору пользователя
    /// </summary>
    /// <remarks>
    /// User уже было занято легаси-сущностью
    /// </remarks>
    [Alias("Person")]
    public interface IPersonGrain : IGrainWithGuidKey, IPerson
    {
        /// <summary>
        /// Заполнить State после создания с нуля при импорте данных
        /// </summary>
        Task CreateAsync(string fullName, AccountName accountName, TeacherKey? teacherKey, CancellationToken cancellationToken = default);

        /// <summary>
        /// Заполнить State после создания с нуля при импорте данных
        /// </summary>
        Task CreateAsync(string fullName, EmailAddress? emailAddress, PhoneNumber? phoneNumber, bool isExternal, CancellationToken cancellationToken = default);

        /// <summary>
        /// Обновить на основе полученных данных
        /// </summary>
        Task UpdateAsync(string fullName, EmailAddress? emailAddress, bool isExternal, CancellationToken cancellationToken = default);

        /// <summary>
        /// Обновить на основе полученных данных
        /// </summary>
        Task UpdateAsync(string fullName, EmailAddress? emailAddress, PhoneNumber? phoneNumber, CancellationToken cancellationToken = default);

        /// <summary>
        /// Обновить идентификатор в гитлабе
        /// </summary>
        Task UpdateGitLabIdAsync(GitLabUserId gitLabUserId, CancellationToken cancellationToken = default);
    }
}
