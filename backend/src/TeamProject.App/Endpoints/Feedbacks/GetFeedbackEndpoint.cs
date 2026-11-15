using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamProject.App.Endpoints.Feedbacks.DTO;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.Core.Domain.Auth;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.Feedbacks
{
    public class GetFeedbackEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/workspaces/{instanceId}/feedback", HandleAsync)
                .RequireAuthorization()
                .WithSummary("Получить собственный отзыв о проекте")
                .WithTags("workspaces")
                .Produces(StatusCodes.Status200OK, typeof(StudentFeedbackDTO));
        }

        private static async Task<IResult> HandleAsync(
           [FromRoute] InstanceId instanceId,
           TeamProjectDbContext dbContext,
           IAuthenticatedUser user,
           CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(instanceId, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            object? dto = null;

            if (projectInstance.IsUserAParticipant(user.Guid))
            {
                var feedback = await dbContext.FeedbacksFromStudents
                    .AsNoTracking()
                    .Where(x => x.InstanceId == instanceId)
                    .Where(x => x.CreatorId == user.Guid)
                    .SingleOrDefaultAsync(cancellationToken);

                if (feedback is not null)
                {
                    dto = new StudentFeedbackDTO()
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
                }
                else
                {
                    dto = new StudentFeedbackDTO();
                }
            }
            else
            {
                return Results.Forbid();
            }

            return Results.Ok(dto);
        }
    }
}
