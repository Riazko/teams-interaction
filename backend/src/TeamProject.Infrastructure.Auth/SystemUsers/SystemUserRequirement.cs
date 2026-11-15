using Microsoft.AspNetCore.Authorization;

namespace TeamProject.Infrastructure.Auth.SystemUsers
{
    /// <summary>
    /// Требование чтобы системный пользователь был в БД ТимПро
    /// </summary>
    internal class SystemUserRequirement : IAuthorizationRequirement
    {
    }
}
