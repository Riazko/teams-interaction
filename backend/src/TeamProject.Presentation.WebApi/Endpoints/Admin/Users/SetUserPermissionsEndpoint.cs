using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Users.Contract;
using TeamProject.Shared;

namespace TeamProject.Presentation.WebApi.Endpoints.Admin.Users
{
    internal class SetUserPermissionsEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPut("/api/v2/admin/users/{userId}/permissions", HandleAsync)
                .RequireAuthorization()
                .WithTags("admin")
                .Produces(StatusCodes.Status204NoContent)
                .Produces(StatusCodes.Status403Forbidden)
                .Produces(StatusCodes.Status404NotFound);
        }

        /// <summary>
        /// Разрешения для пользователя
        /// </summary>
        /// <param name="IsReader">Право просмотра любых данных в системе</param>
        /// <param name="IsAdmin">Право администратора (можно менять любые данные, но не нарушая бизнес-логики)</param>
        private class SetUserPermissionsDTO
        {
            public bool? IsReader { get; set; }
            public bool? IsAdmin { get; set; }
            public bool? IsSuperuser { get; set; }
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] UserGuid userId,
            [FromBody] SetUserPermissionsDTO requestDTO,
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

            UserPermissions permissions = UserPermissions.None;

            if (requestDTO.IsAdmin.HasValue && requestDTO.IsAdmin.Value)
            {
                permissions = UserPermissions.Writer;
            }
            else if (requestDTO.IsReader.HasValue && requestDTO.IsReader.Value)
            {
                permissions = UserPermissions.Reader;
            }

            if (requestDTO.IsSuperuser.HasValue && requestDTO.IsSuperuser.Value)
            {
                permissions |= UserPermissions.Admin;
            }

            await person.SetPermissionsAsync(permissions, cancellationToken);

            return Results.NoContent();
        }
    }
}
