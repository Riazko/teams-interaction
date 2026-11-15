using Microsoft.AspNetCore.Authorization;

namespace TeamProject.Infrastructure.Auth.SystemUsers
{
    internal class SystemUserHandler(ISystemUserInitializer user) : AuthorizationHandler<SystemUserRequirement>
    {
        protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, SystemUserRequirement requirement)
        {
            if (context.User.Identity?.IsAuthenticated != true)
            {
                return;
            }

            try
            {
                await user.InitializeAsync();

                context.Succeed(requirement);
            }
            catch (Exception)
            {
                context.Fail(new AuthorizationFailureReason(this, "Доступ запрещен"));
            }
        }
    }
}
