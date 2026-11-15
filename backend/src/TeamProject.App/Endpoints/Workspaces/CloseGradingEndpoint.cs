using Microsoft.AspNetCore.Mvc;
using TeamProject.App.Services.GradingServices;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Shared;
using TeamProject.Shared.DTO.Outgoing;

namespace TeamProject.App.Endpoints.Workspaces
{
    internal class CloseGradingEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPatch("/api/v2/workspaces/{id}/close-grading", HandleAsync)
                .RequireAuthorization()
                .WithTags("workspaces")
                .WithSummary("Завершить оценивание последней итерации")
                .Produces(StatusCodes.Status204NoContent);
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] InstanceId id,
            ConvertScoresService convertScoresService,
            ICoreDbContext dbContext,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(id, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            if (!projectInstance.HasPermissionToCloseGrading(user))
            {
                return Results.Forbid();
            }

            if (projectInstance.Completed)
            {
                return Results.UnprocessableEntity(new FailureDTO("Ведомость проекта уже закрыта"));
            }

            if (projectInstance.Iterations.Count == 0)
            {
                return Results.UnprocessableEntity(new FailureDTO("В проекте отсутствуют итерации"));
            }

            if (projectInstance.IsIterationsCompleted())
            {
                return Results.UnprocessableEntity(new FailureDTO("Период оценивания уже закрыт"));
            }

            if (!await IsLastIterationScoredByCuratorAsync(convertScoresService, projectInstance, cancellationToken))
            {
                return Results.UnprocessableEntity(new FailureDTO("Не все студенты получили оценку от куратора в последней итерации"));
            }

            projectInstance.CloseGrading();

            await dbContext.SaveChangesAsync(cancellationToken);

            return Results.NoContent();
        }

        private static async Task<bool> IsLastIterationScoredByCuratorAsync(ConvertScoresService convertScoresService, ProjectInstance projectInstance, CancellationToken cancellationToken)
        {
            var lastIteration = projectInstance.Iterations.LastOrDefault();

            if (lastIteration is not null)
            {
                var scoresFromCuratorToStudent = await convertScoresService.GetScoresFromCuratorToStudentAsync(projectInstance.Iterations.Select(x => x.Id), cancellationToken);

                if (scoresFromCuratorToStudent.TryGetValue(lastIteration.Id, out var lastIterationScores))
                {
                    var studentIds = projectInstance.GetParticipants().Select(x => x.StudentId);

                    return studentIds.All(lastIterationScores.ContainsKey);
                }
            }

            return false;
        }
    }
}
