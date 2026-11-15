using TeamProject.Core.Domain.DbContexts;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Shared;

namespace TeamProject.Presentation.WebApi.Endpoints.Iteration
{
    internal class UnPublishIterationDocumentsEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPost("/api/v2/iterations/{iterationId}/documents/results/unpublish", HandleAsync)
                .RequireAuthorization()
                .WithTags("iterations")
                .WithSummary("Отменить публикацию итоговых документов итерации")
                .Produces(StatusCodes.Status204NoContent);
        }

        private record PublishIterationResultDocumentsRequest(string? Comment);

        private static async Task<IResult> HandleAsync(
            [FromRoute] IterationId iterationId,
            [FromBody] PublishIterationResultDocumentsRequest requestDTO,
            ICoreDbContext dbContext,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            if (!user.IsAdmin)
            {
                return Results.Forbid();
            }

            var projectInstance = await dbContext.GetProjectInstanceByIterationIdAsync(iterationId, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            var iteration = projectInstance.GetIterationById(iterationId);

            iteration.UnPublish();

            await dbContext.SaveChangesAsync(cancellationToken);

            return Results.NoContent();
        }
    }
}
