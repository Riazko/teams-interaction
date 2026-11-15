using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.Core.Domain.Auth;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.Workspaces
{
    public class GetProjectInstanceNotificationsEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/workspaces/{instanceId}/notifications", HandleAsync)
                .RequireAuthorization()
                .WithSummary("Уведомления для экземпляра проекта")
                .WithTags("notifications")
                .Produces(StatusCodes.Status200OK, typeof(ProjectInstanceNotificationsDTO));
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

            if (!projectInstance.IsUserAParticipant(user.Guid))
            {
                return Results.Forbid();
            }

            var studentId = projectInstance.GetParticipants()
                .Where(x => x.UserGuid == user.Guid)
                .Single()
                .StudentId;

            var hasPartnerFeedbackForProject = await dbContext.ProjectInstanceProtectionFeedbacks
                .AsNoTracking()
                .Where(x => x.InstanceId == instanceId)
                .AnyAsync(cancellationToken);

            var hasPartnerFeedbackForStudent = await dbContext.ProjectInstanceFeedbacksForStudents
                .AsNoTracking()
                .Where(x => x.InstanceId == instanceId)
                .Where(x => x.StudentId == studentId)
                .AnyAsync(cancellationToken);

            var hasPartnerFeedback = hasPartnerFeedbackForProject || hasPartnerFeedbackForStudent;

            var needToLeaveFeedback = false;

            var hasStudentFeedback = await dbContext.FeedbacksFromStudents
                .AsNoTracking()
                .Where(x => x.InstanceId == instanceId)
                .Where(x => x.CreatorId == user.Guid)
                .AnyAsync(cancellationToken);

            if (!hasStudentFeedback)
            {
                var protection = projectInstance.GetProtection();
                
                var today = DateOnly.FromDateTime(DateTime.UtcNow);
                DateOnly notifyFrom;

                if (await protection.ExistsAsync(cancellationToken))
                {
                    var protectionDetails = await protection.GetDetailsAsync(cancellationToken);

                    notifyFrom = protectionDetails.Date.AddDays(-5);
                }
                else
                {
                    notifyFrom = projectInstance.EduPeriod.GetStartDateOfPeriodForLeavingFeedback();
                }

                DateOnly notifyTo = notifyFrom.AddDays(projectInstance.EduPeriod.Term.GetLengthOfPeriodForLeavingFeedbackInDays());

                if ((notifyFrom <= today) && (today <= notifyTo))
                {
                    needToLeaveFeedback = true;
                }
            }

            return Results.Ok(new ProjectInstanceNotificationsDTO(needToLeaveFeedback, hasPartnerFeedback, hasStudentFeedback));
        }

        private record ProjectInstanceNotificationsDTO(bool YouNeedToLeaveFeedback, bool HasPartnerFeedback, bool HasStudentFeedback);
    }
}
