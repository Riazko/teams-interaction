using TeamProject.App.Services.NotifingServices;
using TeamProject.Core.Domain.Auth;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.Admin
{
    public class SendInvitesEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPost("/api/v2/send/invites", HandleAsync)
                .RequireAuthorization()
                .WithTags("admin");
        }

        private static async Task<IResult> HandleAsync(
            NotifyAboutProjectProtectionService service,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            if (!user.GetOriginalUser().IsAdmin)
            {
                return Results.Forbid();
            }

            await service.NotifyAboutProjectProtectionAsync(cancellationToken);

            return Results.NoContent();
        }
    }
}
