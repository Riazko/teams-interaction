using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using TeamProject.Core.Domain.Auth;
using TeamProject.Modules.Users.Contract;

namespace TeamProject.Infrastructure.Auth.SystemUsers
{
    internal class SystemUser(IHttpContextAccessor httpContextAccessor) : ISystemUser, ISystemUserInitializer
    {
        private bool isInitialized = false;
        private string? name = null;

        public string Name => name ?? throw new NullReferenceException();

        public async Task InitializeAsync(CancellationToken cancellationToken = default)
        {
            if (!isInitialized)
            {
                var httpContext = httpContextAccessor.HttpContext ?? throw new NullReferenceException("HttpContext is null");

                if (httpContext.User.Identity?.AuthenticationType != "Basic")
                {
                    throw new NullReferenceException("Требуется [Basic] аутентификация");
                }

                var usernameClaim = httpContext.User.Claims.SingleOrDefault(claim => claim.Type == BasicAuthentication.CLAIM_TYPE_USERNAME)
                    ?? throw new NullReferenceException($"Claim \"{BasicAuthentication.CLAIM_TYPE_USERNAME}\" not found");

                var passwordClaim = httpContext.User.Claims.SingleOrDefault(claim => claim.Type == BasicAuthentication.CLAIM_TYPE_PASSWORD)
                    ?? throw new NullReferenceException($"Claim \"{BasicAuthentication.CLAIM_TYPE_PASSWORD}\" not found");

                var username = usernameClaim.Value;
                var password = passwordClaim.Value;

                var usersModuleAPI = httpContext.RequestServices.GetRequiredService<IUsersModule>();

                var isValid = await usersModuleAPI.AuthenticateSystemUserAsync(username, password, cancellationToken);

                name = username;
                isInitialized = true;
            }
        }
    }
}
