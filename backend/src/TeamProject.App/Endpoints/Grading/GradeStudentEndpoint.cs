using Microsoft.AspNetCore.Mvc;
using TeamProject.App.DTO.Incoming.Grading;
using TeamProject.App.Repositories;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Core.Domain.Entities;
using TeamProject.Core.Domain.Services;
using TeamProject.Domain.Shared.Messages;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Domain.ValueObjects.Student;
using TeamProject.Shared;
using TeamProject.Shared.DTO.Outgoing;

namespace TeamProject.App.Endpoints.Grading
{
    public class GradeStudentEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPut("/api/v2/iterations/{iterationId}/grades/students/{studentId}", HandleAsync)
                .RequireAuthorization()
                .Produces(StatusCodes.Status204NoContent);
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] IterationId iterationId,
            [FromRoute] StudentId studentId,
            [FromBody] UpdateGradeDTO dto,
            ICoreDbContext dbContext,
            IGradeC2SRepository gradeC2SRepository,
            IGradeS2SRepository gradeS2SRepository,
            IUserActionLog userActionLog,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByIterationIdAsync(iterationId, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound(new FailureDTO("Экземпляр проекта не найден"));
            }

            var iteration = projectInstance.Iterations.Single(x => x.Id == iterationId);

            var isCurator = projectInstance.IsUserACurator(user.Guid);
            var isStudent = projectInstance.IsUserAParticipant(user.Guid);

            var canGrade = isCurator || isStudent; // ставить оценки в итерациях могут только студенты и кураторы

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

            if (!projectInstance.HasStudent(studentId))
            {
                return Results.NotFound("Студент не участвует в этом проекте");
            }

            if (isStudent)
            {
                var grade = await gradeS2SRepository.GetByIdAsync(user.Guid, iterationId, studentId, cancellationToken);

                if (grade is null)
                {
                    if (dto.Score.HasValue)
                    {
                        grade = new EstimationFromStudentToStudent(user.Guid, iterationId, studentId, dto.Score.Value);

                        await gradeS2SRepository.CreateAsync(grade, cancellationToken);

                        await userActionLog.AddAsync(user, projectInstance.Id, $"The user (student) [{user.Guid}] scored the student {grade.StudentId} in the iteration {grade.IterationId} (score: {grade.Score})", cancellationToken);
                    }
                    else
                    {
                        return Results.BadRequest(new FailureDTO("Оценка не может быть пустой"));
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

                    await gradeS2SRepository.UpdateAsync(grade, cancellationToken);

                    if (dto.Score.HasValue)
                    {
                        await userActionLog.AddAsync(user, projectInstance.Id, $"The user (student) [{user.Guid}] scored the student {grade.StudentId} in the iteration {grade.IterationId} (score: {grade.Score})", cancellationToken);
                    }
                }

                return Results.NoContent();
            }

            if (isCurator)
            {
                if (!projectInstance.IsUserTheCuratorOfTheStudent(user.Guid, studentId))
                {
                    return Results.Forbid();
                }

                var grade = await gradeC2SRepository.GetByIdAsync(iterationId, studentId, cancellationToken);

                if (grade is null)
                {
                    if (dto.Score.HasValue)
                    {
                        grade = new EstimationFromCuratorToStudent(user.Guid, iterationId, studentId, dto.Score.Value);

                        await gradeC2SRepository.CreateAsync(grade, cancellationToken);

                        await userActionLog.AddAsync(user, projectInstance.Id, $"The user (curator) [{user.Guid}] scored the student {grade.StudentId} in the iteration {grade.IterationId} (score: {grade.Score})", cancellationToken);
                    }
                    else
                    {
                        return Results.BadRequest(new FailureDTO("Оценка не может быть пустой"));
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

                    await gradeC2SRepository.UpdateAsync(grade, cancellationToken);

                    if (dto.Score.HasValue)
                    {
                        await userActionLog.AddAsync(user, projectInstance.Id, $"The user (curator) [{user.Guid}] scored the student {grade.StudentId} in the iteration {grade.IterationId} (score: {grade.Score})", cancellationToken);
                    }
                }

                return Results.NoContent();
            }

            return Results.Forbid();
        }
    }
}
