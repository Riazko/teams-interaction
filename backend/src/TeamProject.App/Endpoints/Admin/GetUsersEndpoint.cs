using Microsoft.AspNetCore.Mvc;
using TeamProject.Core.Domain.Auth;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Users.Contract;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.Admin
{
    internal class GetUsersEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/admin/users", HandleAsync)
                .RequireAuthorization()
                .WithTags("admin")
                .Produces(StatusCodes.Status200OK, typeof(GetUsersResponseDTO))
                .Produces(StatusCodes.Status403Forbidden);
        }

        private record UserDTO(UserGuid Id, AccountName Username, string Fullname, bool IsReader, bool IsAdmin, bool IsSuperuser);

        private record GetUsersResponseDTO(int Total, IEnumerable<UserDTO> Users);

        private static async Task<IResult> HandleAsync(
            [FromQuery(Name = "search")] string? search,
            [FromQuery(Name = "page")] int? page,
            [FromQuery(Name = "size")] int? size,
            IAuthenticatedUser user,
            IUsersModule usersModule,
            CancellationToken cancellationToken)
        {
            if (!user.GetOriginalUser().IsAdmin)
            {
                return Results.Forbid();
            }

            var pagination = new Pagination(page ?? 1, size ?? 10);

            var (Total, Items) = await usersModule.FindUsersAsync(search, pagination, cancellationToken);

            var users = Items.Select(x =>
            {
                var isReader = x.Permissions.HasFlag(UserPermissions.Reader);
                var isWriter = x.Permissions.HasFlag(UserPermissions.Writer);
                var isSuperuser = x.Permissions.HasFlag(UserPermissions.Admin);

                return new UserDTO(x.Guid, x.Account, x.FullName, isReader || isWriter, isWriter, isSuperuser);
            });

            return Results.Ok(new GetUsersResponseDTO(Total, users));
        }
    }
}
