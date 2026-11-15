using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamProject.App.Endpoints.Feedbacks.DTO;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Shared;
using TeamProject.Shared.DTO.Outgoing;

namespace TeamProject.App.Endpoints.Feedbacks
{
    public class SaveFeedbackEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPut("/api/v2/workspaces/{instanceId}/feedback", HandleAsync)
                .RequireAuthorization()
                .WithSummary("Сохранить собственный отзыв о проекте")
                .WithTags("workspaces")
                .Produces(StatusCodes.Status200OK, typeof(StudentFeedbackDTO));
        }

        private record SaveStudentFeedbackDTO
        {
            public int? CustomerScore { get; init; }
            public int? EmploymentScore { get; init; }
            public string? EmploymentComment { get; init; }
            public int? ProfessionalDevelopmentScore { get; init; }
            public string? ProfessionalDevelopmentComment { get; init; }
            public int? CuratorScore { get; init; }
            public string? CuratorComment { get; init; }
            public int? ProcessScore { get; init; }
            public string? ProcessComment { get; init; }
            public string? Feedback { get; init; }
        }

        private static async Task<IResult> HandleAsync(
           [FromRoute] InstanceId instanceId,
           [FromBody] SaveStudentFeedbackDTO requestDTO,
           TeamProjectDbContext dbContext,
           IAuthenticatedUser user,
           CancellationToken cancellationToken)
        {
            List<string> errors = [];

            if (!requestDTO.CustomerScore.HasValue)
            {
                errors.Add("Не указана оценка партнера");
            }
            else if (requestDTO.CustomerScore.Value < 1 || 5 < requestDTO.CustomerScore.Value)
            {
                errors.Add("Некорректное значение оценки партнера");
            }

            if (!requestDTO.EmploymentScore.HasValue)
            {
                errors.Add("Не указана оценка партнера как работодателя");
            }
            else if (requestDTO.EmploymentScore.Value < 1 || 5 < requestDTO.EmploymentScore.Value)
            {
                errors.Add("Некорректное значение оценки партнера как работодателя");
            }

            if (!requestDTO.ProfessionalDevelopmentScore.HasValue)
            {
                errors.Add("Не указана оценка проекта в контексте проф. развития");
            }
            else if (requestDTO.ProfessionalDevelopmentScore.Value < 1 || 3 < requestDTO.ProfessionalDevelopmentScore.Value)
            {
                errors.Add("Некорректное значение оценки проекта в контексте проф. развития");
            }

            if (!requestDTO.CuratorScore.HasValue)
            {
                errors.Add("Не указана оценка куратора");
            }
            else if (requestDTO.CuratorScore.Value < 1 || 5 < requestDTO.CuratorScore.Value)
            {
                errors.Add("Некорректное значение оценки куратора");
            }

            if (!requestDTO.ProcessScore.HasValue)
            {
                errors.Add("Не указана оценка процесса проектного обучения");
            }
            else if (requestDTO.ProcessScore.Value < 1 || 5 < requestDTO.ProcessScore.Value)
            {
                errors.Add("Некорректное значение оценки процесса проектного обучения");
            }

            if (requestDTO.ProcessScore.HasValue && requestDTO.ProcessScore.Value == 1 && string.IsNullOrEmpty(requestDTO.ProcessComment))
            {
                errors.Add("Укажите причину такой низкой оценки процесса проектного обучения");
            }

            if (errors.Count > 0)
            {
                return Results.BadRequest(new FailureDTO(errors));
            }

            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(instanceId, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            if (projectInstance.IsUserAParticipant(user.Guid))
            {
                var feedback = await dbContext.FeedbacksFromStudents
                    .Where(x => x.InstanceId == instanceId)
                    .Where(x => x.CreatorId == user.Guid)
                    .SingleOrDefaultAsync(cancellationToken);

                if (feedback is null)
                {
                    feedback = new FeedbackFromStudent(instanceId, user.Guid);

                    dbContext.FeedbacksFromStudents.Add(feedback);
                }

                feedback.CustomerScore = requestDTO.CustomerScore ?? 0;
                feedback.CuratorScore = requestDTO.CuratorScore ?? 0;
                feedback.CuratorComment = requestDTO.CuratorComment;
                feedback.EmploymentScore = requestDTO.EmploymentScore ?? 0;
                feedback.EmploymentComment = requestDTO.EmploymentComment;
                feedback.ProfessionalDevelopmentScore = requestDTO.ProfessionalDevelopmentScore ?? 0;
                feedback.ProfessionalDevelopmentComment = requestDTO.ProfessionalDevelopmentComment;
                feedback.ProcessScore = requestDTO.ProcessScore ?? 0;
                feedback.ProcessComment = requestDTO.ProcessComment;
                feedback.Feedback = requestDTO.Feedback;

                await dbContext.SaveChangesAsync(cancellationToken);

                var dto = new StudentFeedbackDTO()
                {
                    CustomerScore = feedback.CustomerScore,
                    CuratorScore = feedback.CuratorScore,
                    CuratorComment = feedback.CuratorComment,
                    EmploymentScore = feedback.EmploymentScore,
                    EmploymentComment = feedback.EmploymentComment,
                    ProfessionalDevelopmentScore = feedback.ProfessionalDevelopmentScore,
                    ProfessionalDevelopmentComment = feedback.ProfessionalDevelopmentComment,
                    ProcessScore = feedback.ProcessScore,
                    ProcessComment = feedback.ProcessComment,
                    Feedback = feedback.Feedback,
                };
                return Results.Ok(dto);
            }
            else
            {
                return Results.Forbid();
            }
        }
    }
}
