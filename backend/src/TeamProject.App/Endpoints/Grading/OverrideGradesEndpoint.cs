using Microsoft.AspNetCore.Mvc;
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
    public class OverrideGradesEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPut("/api/v2/iterations/{iterationId}/grades", HandleAsync)
                .RequireAuthorization()
                .Produces(StatusCodes.Status204NoContent);
        }

        private class OverrideGradesDTO
        {
            public IEnumerable<OverrideGradesStudentToStudentDTO> StudentToStudent { get; set; } = null!;
            public IEnumerable<OverrideGradesStudentToCuratorDTO> StudentToCurator { get; set; } = null!;
            public IEnumerable<OverrideGradesCuratorToStudentDTO> CuratorToStudent { get; set; } = null!;
        }

        private class OverrideGradesStudentToStudentDTO
        {
            public StudentId FromStudentId { get; set; } = null!;
            public StudentId ToStudentId { get; set; } = null!;
            public short Score { get; set; }
        }

        private class OverrideGradesStudentToCuratorDTO
        {
            public StudentId FromStudentId { get; set; } = null!;
            public short Score { get; set; }
        }

        private class OverrideGradesCuratorToStudentDTO
        {
            public StudentId ToStudentId { get; set; } = null!;
            public short Score { get; set; }
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] IterationId iterationId,
            [FromBody] OverrideGradesDTO dto,
            ICoreDbContext dbContext,
            IGradeS2SRepository gradeS2SRepository,
            IGradeS2CRepository gradeS2CRepository,
            IGradeC2SRepository gradeC2SRepository,
            IUserActionLog userActionLog,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            if (!user.IsAdmin)
            {
                return Results.Forbid();
            }

            if (dto.StudentToStudent.Any(x => x.Score < 0 || 100 < x.Score) || dto.StudentToCurator.Any(x => x.Score < 0 || 100 < x.Score) || dto.CuratorToStudent.Any(x => x.Score < 0 || 100 < x.Score))
            {
                return Results.BadRequest("Оценки должны быть в диапазоне от 0 до 100 (включительно)");
            }

            var projectInstance = await dbContext.GetProjectInstanceByIterationIdAsync(iterationId, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            var iteration = projectInstance.Iterations.Single(x => x.Id == iterationId);

            if (projectInstance.Completed)
            {
                return Results.UnprocessableEntity(new FailureDTO(ErrorMessage.PROJECT_INSTANCE_COMPLETED));
            }

            var today = DateOnly.FromDateTime(DateTime.Now);

            var iterationGradingPeriodEnding = projectInstance.GetGradingPeriodForIteration(iterationId).Ending;
            var lastIterationGradingPeriodEnding = projectInstance.GetGradingPeriodForIteration(projectInstance.Iterations.Last().Id).Ending;

            var isIterationGradesEditable = iterationGradingPeriodEnding < today && today < lastIterationGradingPeriodEnding.AddDays(Iteration.DAYS_FOR_OVERRIDE_SCORES_BY_ADMIN);

            if (!isIterationGradesEditable)
            {
                return Results.UnprocessableEntity(new FailureDTO("Период, в котором было доступно редактирование оценок, закрыт"));
            }

            await OverrideStudentToStudentGradesAsync(user, projectInstance, iteration.Id, dto, gradeS2SRepository, userActionLog, cancellationToken);
            await OverrideStudentToCuratorGradesAsync(user, projectInstance, iteration.Id, dto, gradeS2CRepository, userActionLog, cancellationToken);
            await OverrideCuratorToStudentGradesAsync(user, projectInstance, iteration.Id, dto, gradeC2SRepository, userActionLog, cancellationToken);

            return Results.NoContent();
        }

        private static async Task OverrideStudentToStudentGradesAsync(
            IAuthenticatedUser user,
            ProjectInstance projectInstance,
            IterationId iterationId,
            OverrideGradesDTO dto,
            IGradeS2SRepository repository,
            IUserActionLog userActionLog,
            CancellationToken cancellationToken)
        {
            var userToStudentMapping = projectInstance.GetUserToStudentMapping();

            foreach (var overriddenGrade in dto.StudentToStudent)
            {
                if (!projectInstance.HasStudent(overriddenGrade.FromStudentId))
                {
                    continue;
                }

                if (!projectInstance.HasStudent(overriddenGrade.ToStudentId))
                {
                    continue;
                }

                if (overriddenGrade.Score < 0 || 100 < overriddenGrade.Score)
                {
                    continue;
                }

                var fromUserId = userToStudentMapping.Single(x => x.Value == overriddenGrade.FromStudentId).Key;

                short? oldScore = null;

                var grade = await repository.GetByIdAsync(fromUserId, iterationId, overriddenGrade.ToStudentId, cancellationToken);

                if (grade is null)
                {
                    grade = new EstimationFromStudentToStudent(fromUserId, iterationId, overriddenGrade.ToStudentId, overriddenGrade.Score);

                    await repository.CreateAsync(grade, cancellationToken);
                }
                else
                {
                    oldScore = grade.Score;

                    grade.SetScore(overriddenGrade.Score);

                    await repository.UpdateAsync(grade, cancellationToken);
                }

                await userActionLog.AddAsync(
                    user,
                    projectInstance.Id,
                    $"The user (admin) [{user.Guid}] changed the grade from the student {overriddenGrade.FromStudentId} to the student {overriddenGrade.ToStudentId} in the iteration {iterationId} (score: {oldScore} => {overriddenGrade.Score})",
                    cancellationToken);
            }
        }

        private static async Task OverrideStudentToCuratorGradesAsync(
            IAuthenticatedUser user,
            ProjectInstance projectInstance,
            IterationId iterationId,
            OverrideGradesDTO dto,
            IGradeS2CRepository repository,
            IUserActionLog userActionLog,
            CancellationToken cancellationToken)
        {
            var userToStudentMapping = projectInstance.GetUserToStudentMapping();

            foreach (var overriddenGrade in dto.StudentToCurator)
            {
                if (!projectInstance.HasStudent(overriddenGrade.FromStudentId))
                {
                    continue;
                }

                if (overriddenGrade.Score < 0 || 100 < overriddenGrade.Score)
                {
                    continue;
                }

                var fromUserId = userToStudentMapping.Single(x => x.Value == overriddenGrade.FromStudentId).Key;

                short? oldScore = null;

                var grade = await repository.GetByIdAsync(fromUserId, iterationId, cancellationToken);

                if (grade is null)
                {
                    grade = new EstimationFromStudentToCurator(fromUserId, iterationId, overriddenGrade.Score);

                    await repository.CreateAsync(grade, cancellationToken);
                }
                else
                {
                    oldScore = grade.Score;

                    grade.SetScore(overriddenGrade.Score);

                    await repository.UpdateAsync(grade, cancellationToken);
                }

                await userActionLog.AddAsync(
                    user,
                    projectInstance.Id,
                    $"The user (admin) [{user.Guid}] changed the grade from the student {overriddenGrade.FromStudentId} to the curator in the iteration {iterationId} (score: {oldScore} => {overriddenGrade.Score})",
                    cancellationToken);
            }
        }

        private static async Task OverrideCuratorToStudentGradesAsync(
            IAuthenticatedUser user,
            ProjectInstance projectInstance,
            IterationId iterationId,
            OverrideGradesDTO dto,
            IGradeC2SRepository repository,
            IUserActionLog userActionLog,
            CancellationToken cancellationToken)
        {
            foreach (var overriddenGrade in dto.CuratorToStudent)
            {
                if (!projectInstance.HasStudent(overriddenGrade.ToStudentId)) continue;

                if (overriddenGrade.Score < 0 || 100 < overriddenGrade.Score) continue;

                var curatorUserId = projectInstance.GetCuratorOfStudent(overriddenGrade.ToStudentId);

                if (curatorUserId is null) continue;

                short? oldScore = null;

                var grade = await repository.GetByIdAsync(iterationId, overriddenGrade.ToStudentId, cancellationToken);

                if (grade is null)
                {
                    grade = new EstimationFromCuratorToStudent(curatorUserId, iterationId, overriddenGrade.ToStudentId, overriddenGrade.Score);

                    await repository.CreateAsync(grade, cancellationToken);
                }
                else
                {
                    oldScore = grade.Score;

                    grade.SetScore(overriddenGrade.Score);

                    await repository.UpdateAsync(grade, cancellationToken);
                }

                await userActionLog.AddAsync(
                    user,
                    projectInstance.Id,
                    $"The user (admin) [{user.Guid}] changed the grade from the curator to the student {overriddenGrade.ToStudentId} in the iteration {iterationId} (score: {oldScore} => {overriddenGrade.Score})",
                    cancellationToken);
            }
        }
    }
}
