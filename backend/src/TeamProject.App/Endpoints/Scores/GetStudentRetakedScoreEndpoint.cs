using Microsoft.AspNetCore.Mvc;
using TeamProject.App.Endpoints.Scores.DTO;
using TeamProject.App.Repositories;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Student;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.Scores
{
    internal class GetStudentRetakedScoreEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/workspaces/{instanceId}/students/{studentId}/scores/retaked", HandleAsync)
                .RequireAuthorization()
                .WithSummary("Получить оценку за пересдачу")
                .WithTags("scoring")
                .Produces(StatusCodes.Status200OK, typeof(ScoreAndCommentDTO));
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] InstanceId instanceId,
            [FromRoute] StudentId studentId,
            ICoreDbContext dbContext,
            IInstanceStudentResultRepository studentResultRepository,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(instanceId, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            if (!projectInstance.HasPermissionToView(user))
            {
                return Results.Forbid();
            }

            var participant = projectInstance.GetParticipants().SingleOrDefault(x => x.StudentId == studentId);

            if (participant is null)
            {
                return Results.NotFound();
            }

            var studentResult = await studentResultRepository.GetByIdAsync(projectInstance.Id, participant.StudentId, cancellationToken);

            return Results.Ok(new ScoreAndCommentDTO(studentResult?.RetakedScore, studentResult?.RetakeComment));
        }
    }
}
