using TeamProject.Core.Domain.Auth;
using TeamProject.Domain.ValueObjects.ProjectInstance;

namespace TeamProject.Core.Domain.Services
{
    /// <summary>
    /// Журнал действий пользователей
    /// </summary>
    public interface IUserActionLog
    {
        /// <summary>
        /// Добавить запись в журнал действий пользователей
        /// </summary>
        Task AddAsync(IAuthenticatedUser user, InstanceId instanceId, string actionDescription, CancellationToken cancellationToken = default);
    }
}
