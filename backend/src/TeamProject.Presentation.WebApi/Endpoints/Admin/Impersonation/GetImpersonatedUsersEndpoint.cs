using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Users.Contract;
using TeamProject.Shared;

namespace TeamProject.Presentation.WebApi.Endpoints.Admin.Impersonation
{
    internal class GetImpersonatedUsersEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/admin/users/impersonated", HandleAsync)
                .RequireAuthorization()
                .WithTags("users")
                .Produces(StatusCodes.Status200OK, typeof(IEnumerable<UserImpersonationDTO>))
                .Produces(StatusCodes.Status403Forbidden);
        }

        private record UserDTO(UserGuid Id, AccountName Username, string Fullname);
        private record UserImpersonationDTO(UserDTO Original, UserDTO Impersonation);

        private static async Task<IResult> HandleAsync(IAuthenticatedUser user, IUsersModule usersModule, CancellationToken cancellationToken)
        {
            if (!user.GetOriginalUser().IsAdmin)
            {
                return Results.Forbid();
            }

            var impersonations = await usersModule.GetImpersonationsAsync(cancellationToken);

            var dtos = new List<UserImpersonationDTO>();

            var mapImpersonationTask = impersonations.Select(async impersonation =>
            {
                var srcPerson = await usersModule.GetPerson(impersonation.Key).GetDetailsAsync(cancellationToken);
                var dstPerson = await usersModule.GetPerson(impersonation.Value).GetDetailsAsync(cancellationToken);

                var srcPersonDto = new UserDTO(srcPerson.Guid, srcPerson.Account, srcPerson.FullName);
                var dstPersonDto = new UserDTO(dstPerson.Guid, dstPerson.Account, dstPerson.FullName);

                return new UserImpersonationDTO(srcPersonDto, dstPersonDto);
            });

            var dto = await Task.WhenAll(mapImpersonationTask);

            return Results.Ok(dto);
        }
    }
}
