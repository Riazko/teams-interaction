using Microsoft.AspNetCore.Mvc;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.App.Repositories;
using TeamProject.Core.Domain.Auth;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.Iterations
{
    internal class GetIterationTaskAttachmentsEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            // используется для выбора исполнителя задачи
            builder
                .MapGet("/api/v2/iterations/{iterationId}/tasks/attachments", HandleAsync)
                .RequireAuthorization()
                .WithTags("iterations")
                .WithSummary("Получить приложения к задачам к итерации")
                .Produces(StatusCodes.Status200OK, typeof(IEnumerable<GetIterationTaskAttachmentsResponseItem>));
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] IterationId iterationId,
            TeamProjectDbContext dbContext,
            ITaskAttachmentRepository taskAttachmentRepository,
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

            var taskAttachments = await taskAttachmentRepository.GetByIterationIdAsync(iterationId, cancellationToken);

            var buildDtoTask = taskAttachments.Select(async x =>
            {
                var creator = await x.GetCreatorAsync(cancellationToken);

                return new GetIterationTaskAttachmentsResponseItem()
                {
                    Id = x.Id,
                    CreatedAt = x.CreatedAt,
                    Author = creator.FullName,
                    Title = x.Filename,
                    Filename = x.Filename,
                };
            });

            var dto = await Task.WhenAll(buildDtoTask);

            return Results.Ok(dto);
        }

        private record GetIterationTaskAttachmentsResponseItem
        {
            public int Id { get; init; }
            public DateTime CreatedAt { get; init; }
            public string Author { get; init; } = null!;
            public string Title { get; init; } = null!;
            public string Filename { get; init; } = null!;
        }
    }
}
