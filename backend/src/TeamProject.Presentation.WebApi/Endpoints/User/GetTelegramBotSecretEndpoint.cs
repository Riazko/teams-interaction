using TeamProject.Modules.Users.Contract;
using TeamProject.Shared;

namespace TeamProject.Presentation.WebApi.Endpoints.User
{
    internal class GetTelegramBotSecretEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/user/tg-token", HandleAsync)
                .RequireAuthorization()
                .WithTags("user")
                .Produces(StatusCodes.Status200OK, typeof(GetTelegramBotSecretResponseDTO));
        }

        private record GetTelegramBotSecretResponseDTO(string Token);

        private static async Task<IResult> HandleAsync(
            IAuthenticatedUser user,
            IUsersModule usersModule,
            CancellationToken cancellationToken)
        {
            var secret = await usersModule
                .GetPerson(user.Guid)
                .GenerateInvitationCodeAsync(cancellationToken);

            return Results.Ok(new GetTelegramBotSecretResponseDTO(secret));
        }
    }
}
