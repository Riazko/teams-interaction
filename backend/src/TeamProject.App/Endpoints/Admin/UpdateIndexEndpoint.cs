using TeamProject.Core.Domain.Auth;
using TeamProject.Presentation.Scheduler.Services;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.Admin
{
    public class UpdateIndexEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPost("/api/v2/update/index", HandleAsync)
                .RequireAuthorization()
                .WithTags("admin");
        }

        private static async Task<IResult> HandleAsync(
            IUpdateCatalogService service,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            if (!user.GetOriginalUser().IsAdmin)
            {
                return Results.Forbid();
            }

            await service.Execute(cancellationToken);

            return Results.NoContent();
        }
    }
}
