using TeamProject.Core.Domain.DbContexts;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Shared;
using TeamProject.Shared.DTO.Outgoing;

namespace TeamProject.Presentation.WebApi.Endpoints.Workspace.Actions
{
    internal class PublishProjectResultDocumentsEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPost("/api/v2/workspaces/{id}/documents/results/publish", HandleAsync)
                .RequireAuthorization()
                .WithTags("workspaces")
                .WithSummary("Опубликовать документы в папке итогов проекта")
                .Produces(StatusCodes.Status204NoContent);
        }

        private record PublishProjectResultDocumentsRequest(string? Comment);

        private static async Task<IResult> HandleAsync(
            [FromRoute] InstanceId id,
            [FromBody] PublishProjectResultDocumentsRequest requestDTO,
            ICoreDbContext dbContext,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(id, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            var result = projectInstance.PublishResultDocuments(user, requestDTO.Comment);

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
