using Microsoft.AspNetCore.Mvc;
using TeamProject.App.DTO.Incoming.Grading;
using TeamProject.App.Repositories;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.Shared.Messages;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Shared;
using TeamProject.Shared.DTO.Outgoing;

namespace TeamProject.App.Endpoints.Grading
{
    public class GradeCuratorEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPut("/api/v2/iterations/{iterationId}/grades/curator", HandleAsync)
                .RequireAuthorization()
                .Produces(StatusCodes.Status204NoContent);
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] IterationId iterationId,
            [FromBody] UpdateGradeDTO dto,
            ICoreDbContext dbContext,
            IGradeS2CRepository gradeS2CRepository,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByIterationIdAsync(iterationId, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            var canGrade = projectInstance.IsUserAParticipant(user.Guid); // ставить оценки куратору в итерациях могут только студенты

            if (!canGrade)
            {
                return Results.Forbid();
            }

            if (projectInstance.Completed)
            {
                return Results.UnprocessableEntity(new FailureDTO(ErrorMessage.PROJECT_INSTANCE_COMPLETED));
            }

            if (projectInstance.GradingClosed)
            {
                return Results.UnprocessableEntity(new FailureDTO(ErrorMessage.GRADING_MANUALLY_CLOSED));
            }

            if (!projectInstance.GetGradingPeriodForIteration(iterationId).IsTodayInRange())
            {
                return Results.UnprocessableEntity(new FailureDTO("Период для оценивания еще не начался или уже завершен")); // TODO: разделить на два сообщения
            }

            var grade = await gradeS2CRepository.GetByIdAsync(user.Guid, iterationId, cancellationToken);

            if (grade is null)
            {
                if (dto.Score.HasValue)
                {
                    grade = new EstimationFromStudentToCurator(user.Guid, iterationId, dto.Score.Value);

                    await gradeS2CRepository.CreateAsync(grade, cancellationToken);
                }
                else
                {
                    return Results.UnprocessableEntity(new FailureDTO("Оценка не может быть пустой"));
                }
            }
            else
            {
                if (dto.Score.HasValue)
                {
                    grade.SetScore(dto.Score.Value);
                }
                else
                {
                    grade.SetComment(dto.Comment);
                }

                await gradeS2CRepository.UpdateAsync(grade, cancellationToken);
            }

            return Results.NoContent();
        }
    }
}
