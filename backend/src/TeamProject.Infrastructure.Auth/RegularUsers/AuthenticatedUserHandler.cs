using Microsoft.AspNetCore.Authorization;

namespace TeamProject.Infrastructure.Auth.RegularUsers
{
    internal class AuthenticatedUserHandler(IAuthenticatedUserInitializer user) : AuthorizationHandler<AuthenticatedUserRequirement>
    {
        protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, AuthenticatedUserRequirement requirement)
        {
            if (context.User.Identity?.IsAuthenticated != true)
            {
                return;
            }

            var success = await user.InitializeAsync();

            if (success)
            {
                context.Succeed(requirement);
            }
            else
            {
                context.Fail(new AuthorizationFailureReason(this, "Вы не участвуете в проектах"));
            }
        }
    }
}
