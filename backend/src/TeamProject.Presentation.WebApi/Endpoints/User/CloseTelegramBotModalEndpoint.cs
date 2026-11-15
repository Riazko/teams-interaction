using TeamProject.Modules.Users.Contract;
using TeamProject.Shared;

namespace TeamProject.Presentation.WebApi.Endpoints.User
{
    internal class CloseTelegramBotModalEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPut("/api/v2/user/telegram-bot-invitation/close", HandleAsync)
                .RequireAuthorization()
                .WithTags("user")
                .Produces(StatusCodes.Status204NoContent);
        }

        private static async Task<IResult> HandleAsync(
            IAuthenticatedUser user,
            IUsersModule usersModule,
            CancellationToken cancellationToken)
        {
            await usersModule
                .GetPerson(user.Guid)
                .CloseBotModalAsync(cancellationToken);

            return Results.NoContent();
        }
    }
}
