using TeamProject.Shared;

namespace TeamProject.Presentation.WebApi.Endpoints.User
{
    internal class GetIsAdminEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/user/is-admin", HandleAsync)
                .RequireAuthorization()
                .WithTags("user")
                .Produces(StatusCodes.Status200OK, typeof(GetIsAdminResponseDTO));
        }

        private record GetIsAdminResponseDTO(bool IsAdmin);

        private static Task<IResult> HandleAsync(IAuthenticatedUser user)
        {
            return Task.FromResult(Results.Ok(new GetIsAdminResponseDTO(user.GetOriginalUser().IsAdmin)));
        }
    }
}
