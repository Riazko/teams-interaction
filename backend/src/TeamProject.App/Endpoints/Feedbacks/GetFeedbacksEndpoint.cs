using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Modules.Users.Contract;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.Feedbacks
{
    public class GetFeedbacksEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/workspaces/{instanceId}/feedbacks", HandleAsync)
                .RequireAuthorization()
                .WithSummary("Получить отзывы о проекте")
                .WithTags("workspaces")
                .Produces(StatusCodes.Status200OK, typeof(FeedbacksForStudentDto));
        }

        private static async Task<IResult> HandleAsync(
           [FromRoute] InstanceId instanceId,
           IAuthenticatedUser user,
           TeamProjectDbContext dbContext,
           IUsersModule usersModule,
           CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(instanceId, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            if (!projectInstance.IsUserAParticipant(user.Guid))
            {
                return Results.Forbid();
            }

            var feedbacksForProjectDto = new List<FeedbackForProjectDto>();
            var FeedbacksForStudentDto = new List<FeedbackForStudentDto>();

            var studentId = projectInstance.GetParticipants()
                .Where(x => x.UserGuid == user.Guid)
                .Single()
                .StudentId;

            var feedbacksForProject = await dbContext.ProjectInstanceProtectionFeedbacks
                .AsNoTracking()
                .Where(x => x.InstanceId == instanceId)
                .ToListAsync(cancellationToken);

            var feedbacksForStudent = await dbContext.ProjectInstanceFeedbacksForStudents
                .AsNoTracking()
                .Where(x => x.InstanceId == instanceId)
                .Where(x => x.StudentId == studentId)
                .ToListAsync(cancellationToken);

            foreach (var fp in feedbacksForProject)
            {
                var author = await fp.GetCreatorAsync(cancellationToken);

                if (author is not null)
                {
                    feedbacksForProjectDto.Add(new FeedbackForProjectDto(author.FullName, GetRoleCode(fp.RoleId), fp.Score, fp.Stars, fp.Feedback));
                }
            }

            foreach (var fs in feedbacksForStudent)
            {
                var author = await fs.GetCreatorAsync(cancellationToken);

                if (author is not null)
                {
                    FeedbacksForStudentDto.Add(new FeedbackForStudentDto(author.FullName, GetRoleCode(fs.AuthorRoleId), fs.EmploymentPotential.GetTitle(), fs.Stars, fs.Feedback));
                }
            }

            return Results.Ok(new FeedbacksForStudentDto(feedbacksForProjectDto, FeedbacksForStudentDto));
        }

        private record FeedbacksForStudentDto(IEnumerable<FeedbackForProjectDto> Feedbacks, IEnumerable<FeedbackForStudentDto> StudentFeedbacks);

        private record FeedbackForProjectDto(string PersonName, string? Role, int Score, int? Stars, string? Feedback);
        private record FeedbackForStudentDto(string PersonName, string? Role, string? EmploymentPotential,  int? Stars, string? Feedback);

        private static string? GetRoleCode(UserRoleInProject userRole)
        {
            return userRole switch
            {
                UserRoleInProject.Customer => "customer",
                UserRoleInProject.Expert => "expert",
                _ => null,
            };
        }
    }
}
