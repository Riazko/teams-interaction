using Microsoft.AspNetCore.Authorization;

namespace TeamProject.Infrastructure.Auth.RegularUsers
{
    /// <summary>
    /// Требование чтобы аутентифицированный пользователь был в БД ТимПро
    /// </summary>
    public class AuthenticatedUserRequirement : IAuthorizationRequirement
    {
    }
}
