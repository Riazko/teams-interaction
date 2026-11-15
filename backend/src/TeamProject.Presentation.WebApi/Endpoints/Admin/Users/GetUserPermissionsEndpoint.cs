using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Users.Contract;
using TeamProject.Shared;

namespace TeamProject.Presentation.WebApi.Endpoints.Admin.Users
{
    internal class GetUserPermissionsEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/admin/users/{userId}/permissions", HandleAsync)
                .RequireAuthorization()
                .WithTags("admin")
                .Produces(StatusCodes.Status200OK, typeof(GetUserPermissionsResponse))
                .Produces(StatusCodes.Status403Forbidden)
                .Produces(StatusCodes.Status404NotFound);
        }

        private record GetUserPermissionsResponse(AccountName Username, string Fullname, bool IsReader, bool IsAdmin, bool IsSuperuser);

        private static async Task<IResult> HandleAsync(
            [FromRoute] UserGuid userId,
            IAuthenticatedUser user,
            IUsersModule usersModule,
            CancellationToken cancellationToken)
        {
            if (!user.GetOriginalUser().IsAdmin)
            {
                return Results.Forbid();
            }

            var person = usersModule.GetPerson(userId);

            if (!await person.ExistsAsync(cancellationToken))
            {
                return Results.NotFound();
            }

            var personDetails = await person.GetDetailsAsync(cancellationToken);

            var isReader = personDetails.Permissions.HasFlag(UserPermissions.Reader);
            var isWriter = personDetails.Permissions.HasFlag(UserPermissions.Writer);
            var isSuperuser = personDetails.Permissions.HasFlag(UserPermissions.Admin);


            return Results.Ok(new GetUserPermissionsResponse(personDetails.Account, personDetails.FullName, isReader || isWriter, isWriter, isSuperuser));
        }
    }
}
