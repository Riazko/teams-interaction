using Microsoft.AspNetCore.Mvc;
using TeamProject.App.Services;
using TeamProject.Core.Domain.Auth;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Shared;
using TeamProject.Shared.DTO.Outgoing;

namespace TeamProject.App.Endpoints.Workspaces
{
    public class SyncWithGitLabEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPost("/api/v2/workspaces/{id}/git/create", HandleAsync)
                .RequireAuthorization()
                .Produces(StatusCodes.Status204NoContent);
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] InstanceId id,
            [FromServices] CreateGitLabWorkspaceService service,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            var result = await service.CreateGitLabWorkspaceAsync(user, id, cancellationToken);

            return result ? Results.NoContent() : Results.UnprocessableEntity(new FailureDTO(result.Errors));
        }
    }
}
