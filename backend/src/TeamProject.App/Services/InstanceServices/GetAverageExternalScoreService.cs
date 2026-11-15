using Microsoft.EntityFrameworkCore;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.Core.Domain.Entities;

namespace TeamProject.App.Services.InstanceServices
{
    public class GetAverageExternalScoreService(TeamProjectDbContext dbContext)
    {
        public async Task<int?> CalculateAverageExternalScoreAsync(ProjectInstance projectInstance, CancellationToken cancellationToken = default)
        {
            var feedbacksForProject = await dbContext.ProjectInstanceProtectionFeedbacks
                .AsNoTracking()
                .Where(x => x.InstanceId == projectInstance.Id)
                .ToListAsync(cancellationToken);

            var userIds = projectInstance.Experts
                .Select(x => x.PersonId)
                .Distinct();

            var customerFeedback = feedbacksForProject
                .Where(x => x.RoleId == UserRoleInProject.Customer)
                .SingleOrDefault();

            var expertFeedbacks = feedbacksForProject
                .Where(x => x.RoleId == UserRoleInProject.Expert)
                .Where(x => userIds.Contains(x.CreatorId.Value));

            if (expertFeedbacks.Any())
            {
                double expertAvgScore = expertFeedbacks.Select(x => x.Score).Average();

                if (customerFeedback is not null)
                {
                    // есть оценка заказчика и хотя бы одна оценка эксперта
                    return (int)Math.Round((0.5 * customerFeedback.Score) + (0.5 * expertAvgScore), MidpointRounding.AwayFromZero);
                }
                else
                {
                    // нет оценки заказчика, есть хотя бы одна оценка эксперта
                    return (int)Math.Round(expertAvgScore, MidpointRounding.AwayFromZero);
                }
            }
            else if (customerFeedback is not null)
            {
                // есть оценка заказчика, нет ни одной оценки эксперта
                return customerFeedback.Score;
            }

            // нет ни одной оценки
            return null;
        }
    }
}
