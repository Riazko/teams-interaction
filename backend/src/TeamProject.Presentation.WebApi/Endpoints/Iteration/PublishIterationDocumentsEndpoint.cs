using TeamProject.Core.Domain.DbContexts;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Shared;
using TeamProject.Shared.DTO.Outgoing;

namespace TeamProject.Presentation.WebApi.Endpoints.Iteration
{
    internal class PublishIterationDocumentsEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPost("/api/v2/iterations/{iterationId}/documents/results/publish", HandleAsync)
                .RequireAuthorization()
                .WithTags("iterations")
                .WithSummary("Опубликовать итоговые документы итерации")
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
            var projectInstance = await dbContext.GetProjectInstanceByIterationIdAsync(iterationId, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            var iteration = projectInstance.GetIterationById(iterationId);

            var avialability = projectInstance.CanPublishIterationResults(user, iteration);

            if (!avialability)
            {
                return Results.UnprocessableEntity(new FailureDTO(avialability.Reasons));
            }

            iteration.Publish(user.Guid, projectInstance.GetUserRoleTitle(user.Guid), requestDTO.Comment);

            await dbContext.SaveChangesAsync(cancellationToken);

            return Results.NoContent();
        }
    }
}
