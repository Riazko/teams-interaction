using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Users.Contract;
using TeamProject.Shared;

namespace TeamProject.Presentation.WebApi.Endpoints.Telegram
{
    internal class GetUserByInvitationCodeEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/telegram/register", HandleAsync)
                .AllowAnonymous()
                .WithTags("telegram")
                .Produces(StatusCodes.Status200OK, typeof(UserIdDTO));
        }

        private record UserIdDTO(UserGuid UserId);

        private static async Task<IResult> HandleAsync(
            [FromQuery(Name = "token")] string secret,
            IUsersModule usersModule,
            CancellationToken cancellationToken)
        {
            var userId = await usersModule.GetUserIdByInvitationCodeAsync(secret, cancellationToken);

            if (userId is not null)
            {
                return Results.Ok(new UserIdDTO(userId));
            }
            else
            {
                return Results.NotFound();
            }
        }
    }
}
