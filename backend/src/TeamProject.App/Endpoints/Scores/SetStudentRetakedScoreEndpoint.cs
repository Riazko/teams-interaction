using Microsoft.AspNetCore.Mvc;
using TeamProject.App.Endpoints.Scores.DTO;
using TeamProject.App.Repositories;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Student;
using TeamProject.Integrations.ServiceBus.Contract;
using TeamProject.Shared;
using TeamProject.Shared.DTO.Outgoing;

namespace TeamProject.App.Endpoints.Scores
{
    internal class SetStudentRetakedScoreEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPut("/api/v2/workspaces/{instanceId}/students/{studentId}/scores/retaked", HandleAsync)
                .RequireAuthorization()
                .WithSummary("Поставить оценку за пересдачу")
                .WithTags("scoring")
                .Produces(StatusCodes.Status204NoContent);
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] InstanceId instanceId,
            [FromRoute] StudentId studentId,
            [FromBody] ScoreAndCommentDTO requestDTO,
            ICoreDbContext dbContext,
            IInstanceStudentResultRepository studentResultRepository,
            IServiceBusClient serviceBusClient,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            if (requestDTO.Score.HasValue && (requestDTO.Score.Value < 0 || 100 < requestDTO.Score.Value))
            {
                return Results.BadRequest(new FailureDTO("Некорректное значение оценки"));
            }

            if (!string.IsNullOrEmpty(requestDTO.Comment) && 255 < requestDTO.Comment.Length)
            {
                return Results.BadRequest(new FailureDTO("Максимальная длина комментария 255 символов"));
            }

            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(instanceId, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            var student = projectInstance.GetParticipants().SingleOrDefault(x => x.StudentId == studentId);

            if (student is null)
            {
                return Results.NotFound();
            }

            var canGrade = user.IsAdmin || projectInstance.IsUserTheCuratorOfTheStudent(user.Guid, studentId) || projectInstance.IsUserAProgramHead(user.Guid);

            if (!canGrade)
            {
                return Results.Forbid();
            }

            var result = await studentResultRepository.GetByIdAsync(projectInstance.Id, studentId, cancellationToken);

            if (requestDTO.Score.HasValue)
            {
                if (result is not null)
                {
                    result.SetRetakedScore(requestDTO.Score.Value, requestDTO.Comment);

                    await studentResultRepository.UpdateAsync(result, cancellationToken);
                }
                else
                {
                    result = new InstanceStudentResult(projectInstance.Id, studentId, 0, 0);

                    await studentResultRepository.CreateAsync(result, cancellationToken);
                }
            }
            else
            {
                if (result is not null)
                {
                    result.ClearRetakedScore();

                    await studentResultRepository.UpdateAsync(result, cancellationToken);
                }
            }

            await serviceBusClient.CreateCertificateForStudentAsync(studentId, cancellationToken);

            return Results.NoContent();
        }
    }
}
