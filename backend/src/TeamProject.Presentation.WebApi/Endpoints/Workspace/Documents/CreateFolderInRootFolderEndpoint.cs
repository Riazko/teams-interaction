using TeamProject.Core.Domain.DbContexts;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Presentation.WebApi.Endpoints.Workspace.Documents.DTO;
using TeamProject.Shared;
using TeamProject.Shared.DTO.Outgoing;

namespace TeamProject.Presentation.WebApi.Endpoints.Workspace.Documents
{
    internal class CreateFolderInRootFolderEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPost("/api/v2/workspaces/{id}/documents/folders", HandleAsync)
                .RequireAuthorization()
                .WithTags("workspaces")
                .WithSummary("Создать документ в корневой папке")
                .Produces(StatusCodes.Status204NoContent);
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] InstanceId id,
            [FromBody] CreateFolderDTO requestDTO,
            ICoreDbContext dbContext,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(requestDTO.Title))
            {
                return Results.BadRequest(new FailureDTO("Не указано название создаваемой папки"));
            }

            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(id, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            var result = projectInstance.CreateFolderInTheRootFolder(user, requestDTO.Title, requestDTO.Description);

            if (result)
            {
                await dbContext.SaveChangesAsync(cancellationToken);

                return Results.NoContent();
            }
            else
            {
                return Results.UnprocessableEntity(new FailureDTO(result.Errors));
            }
        }
    }
}
