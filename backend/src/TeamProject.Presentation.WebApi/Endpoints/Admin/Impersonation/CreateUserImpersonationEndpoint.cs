using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Users.Contract;
using TeamProject.Shared;

namespace TeamProject.Presentation.WebApi.Endpoints.Admin.Impersonation
{
    internal class CreateUserImpersonationEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPut("/api/v2/admin/users/{userId}/impersonation", HandleAsync)
                .RequireAuthorization()
                .WithTags("users")
                .Produces(StatusCodes.Status204NoContent)
                .Produces(StatusCodes.Status400BadRequest)
                .Produces(StatusCodes.Status403Forbidden);
        }

        private record CreateUserImpersonationRequestDTO(UserGuid? UserId);

        private static async Task<IResult> HandleAsync(
            [FromRoute] UserGuid userId,
            [FromBody] CreateUserImpersonationRequestDTO requestDTO,
            IAuthenticatedUser user,
            IUsersModule usersModule,
            CancellationToken cancellationToken)
        {
            if (!user.GetOriginalUser().IsAdmin)
            {
                return Results.Forbid();
            }

            if (requestDTO.UserId is null)
            {
                return Results.BadRequest();
            }

            await usersModule.EnableImpersonationAsync(userId, requestDTO.UserId, cancellationToken);

            return Results.NoContent();
        }
    }
}
