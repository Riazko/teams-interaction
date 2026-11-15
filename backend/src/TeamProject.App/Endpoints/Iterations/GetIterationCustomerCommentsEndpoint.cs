using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.Iterations
{
    internal class GetIterationCustomerCommentsEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            // используется для выбора исполнителя задачи
            builder
                .MapGet("/api/v2/iterations/{iterationId}/customer-comments", HandleAsync)
                .RequireAuthorization()
                .WithTags("iterations")
                .WithSummary("Получить отзывы заказчика к итерации")
                .Produces(StatusCodes.Status200OK, typeof(IEnumerable<IterationFeedbackEntity>));
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] IterationId iterationId,
            TeamProjectDbContext dbContext,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByIterationIdAsync(iterationId, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            if (!projectInstance.HasPermissionToView(user))
            {
                return Results.Forbid();
            }

            var comments = await dbContext.IterationFeedbacks
                .AsNoTracking()
                .Where(x => x.IterationId == iterationId)
                .OrderBy(x => x.CreatedAt)
                .ToArrayAsync(cancellationToken);

            return Results.Ok(comments);
        }
    }
}
