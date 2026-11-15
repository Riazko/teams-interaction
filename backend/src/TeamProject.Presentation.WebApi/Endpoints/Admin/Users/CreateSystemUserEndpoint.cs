using TeamProject.Modules.Users.Contract;
using TeamProject.Shared;

namespace TeamProject.Presentation.WebApi.Endpoints.Admin.Users
{
    internal class CreateSystemUserEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPost("/api/v2/users/system", HandleAsync)
                .RequireAuthorization()
                .WithTags("users")
                .Produces(StatusCodes.Status204NoContent)
                .Produces(StatusCodes.Status400BadRequest)
                .Produces(StatusCodes.Status403Forbidden);
        }

        private class CreateSystemUserRequestDTO
        {
            public string? Login { get; set; }
            public string? Password { get; set; }
        }

        private static async Task<IResult> HandleAsync(
            [FromBody] CreateSystemUserRequestDTO requestDTO,
            IAuthenticatedUser user,
            IUsersModule usersModule,
            CancellationToken cancellationToken)
        {
            if (!user.GetOriginalUser().IsAdmin)
            {
                return Results.Forbid();
            }

            if (string.IsNullOrEmpty(requestDTO.Login))
            {
                return Results.BadRequest(new { Message = "Login can not be empty" });
            }

            if (string.IsNullOrEmpty(requestDTO.Password))
            {
                return Results.BadRequest(new { Message = "Password can not be empty" });
            }

            await usersModule.CreateSystemUserAsync(requestDTO.Login, requestDTO.Password, cancellationToken);

            return Results.NoContent();
        }
    }
}
