using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.Core.Domain.Auth;
using TeamProject.Domain.ValueObjects.Period;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.Global
{
    public class GetNotificationsEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/catalog/notifications", HandleAsync)
                .RequireAuthorization()
                .WithSummary("Уведомления проектов")
                .WithTags("notifications")
                .Produces(StatusCodes.Status200OK, typeof(GetNotificationsDTO));
        }

        private static async Task<IResult> HandleAsync(
            [FromQuery] EduYear year,
            [FromQuery] EduTerm term,
            TeamProjectDbContext dbContext,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            var rows = await dbContext.ProjectInstances
                .AsNoTracking()
                .Include(x => x.Project)
                .Where(x => x.Project.EduYear == year)
                .Where(x => x.Project.EduTerm == term)
                .Where(x => dbContext.Participants.Any(participant => participant.InstanceId == x.Id && participant.UserGuid == user.Guid))
                .GroupJoin(dbContext.ProjectInstanceProtections, x => x.Id, x => x.InstanceId, (instance, protections) => new
                {
                    ProjectInstance = instance,
                    Protections = protections,
                })
                .SelectMany(joined => joined.Protections.DefaultIfEmpty(), (joined, protection) => new
                {
                    joined.ProjectInstance,
                    Protection = protection,
                })
                .Select(x => new
                {
                    x.ProjectInstance,
                    x.Protection,
                    HasFeedback = dbContext.FeedbacksFromStudents.Any(feedback => feedback.InstanceId == x.ProjectInstance.Id && feedback.CreatorId == user.Guid),
                })
                .ToListAsync(cancellationToken);

            var needToLeaveFeedback = false;
            var hasPartnerFeedback = false;
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var eduPeriod = new EduPeriod(year, term);

            foreach (var row in rows)
            {
                if (await dbContext.ProjectInstanceProtectionFeedbacks.Where(x => x.InstanceId == row.ProjectInstance.Id).AnyAsync(cancellationToken))
                {
                    hasPartnerFeedback = true;
                }

                var student = await dbContext.Participants
                    .AsNoTracking()
                    .Where(x => x.InstanceId == row.ProjectInstance.Id)
                    .Where(x => x.UserGuid == user.Guid)
                    .SingleOrDefaultAsync(cancellationToken);

                var studentId = student?.StudentId;

                if (studentId is not null)
                {
                    if (await dbContext.ProjectInstanceFeedbacksForStudents.Where(x => x.InstanceId == row.ProjectInstance.Id).Where(x => x.StudentId == studentId).AnyAsync(cancellationToken))
                    {
                        hasPartnerFeedback = true;
                    }
                }

                if (row.HasFeedback)
                {
                    continue;
                }

                DateOnly notifyFrom;

                if (row.Protection is not null)
                {
                    notifyFrom = row.Protection.Date.AddDays(-5);
                }
                else
                {
                    notifyFrom = eduPeriod.GetStartDateOfPeriodForLeavingFeedback();
                }

                DateOnly notifyTo = notifyFrom.AddDays(term.GetLengthOfPeriodForLeavingFeedbackInDays());

                if ((notifyFrom <= today) && (today <= notifyTo))
                {
                    needToLeaveFeedback = true;
                }
            }

            return Results.Ok(new GetNotificationsDTO(needToLeaveFeedback, hasPartnerFeedback));
        }

        private record GetNotificationsDTO(bool YouNeedToLeaveFeedback, bool HasPartnerFeedback);
    }
}
