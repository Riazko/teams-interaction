using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Users.Contract;
using TeamProject.Shared;
using TeamProject.Shared.EventBus;

namespace TeamProject.Presentation.WebApi.Endpoints.Admin.Users
{
    internal class UpdateUserInfoEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPost("/api/v2/admin/users/{userId}/update", HandleAsync)
                .RequireAuthorization()
                .WithTags("admin")
                .Produces(StatusCodes.Status204NoContent)
                .Produces(StatusCodes.Status403Forbidden)
                .Produces(StatusCodes.Status404NotFound);
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] UserGuid userId,
            IEventBus eventBus,
            IAuthenticatedUser user,
            IUsersModule usersModule,
            CancellationToken cancellationToken)
        {
            if (!user.GetOriginalUser().IsAdmin)
            {
                return Results.Forbid();
            }

            var person = usersModule.GetPerson(userId);

            if (await person.ExistsAsync(cancellationToken))
            {
                await person.EnqueueUpdateAsync(cancellationToken);

                return Results.NoContent();
            }
            else
            {
                return Results.NotFound();
            }
        }
    }
}
