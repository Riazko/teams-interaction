using Microsoft.EntityFrameworkCore;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.Presentation.Scheduler.Services;

namespace TeamProject.App.Services.BackgroundServices
{
    public class AutoApproveShowcaseService(TeamProjectDbContext dbContext) : IAutoApproveShowcaseService
    {
        public async Task AutoApproveShowcases(CancellationToken cancellationToken = default)
        {
            var today = DateOnly.FromDateTime(DateTime.Now.Date);
            var refDate = GetDateSpecifiedNumberOfWorkingDaysAgo(today, 5);

            var projectInstanceIds = await dbContext.ProjectInstances
                .Where(x => x.SentToCustomer)
                .Where(x => x.SentToCustomerAt <= refDate)
                .Select(x => x.Id)
                .ToArrayAsync(cancellationToken);

            foreach (var projectInstanceId in projectInstanceIds)
            {
                var projectInstance = await dbContext.GetProjectInstanceByIdAsync(projectInstanceId, cancellationToken);

                if (projectInstance is null) continue;

                if (projectInstance.PermissionToPublish is null)
                {
                    projectInstance.AutoPublish();

                    await dbContext.SaveChangesAsync(cancellationToken);
                }
            }
        }

        /// <summary>
        /// Получить дату, которая была заданное количество рабочих дней назад
        /// </summary>
        private static DateOnly GetDateSpecifiedNumberOfWorkingDaysAgo(DateOnly today, int workdaysAgo)
        {
            var date = today.DayOfWeek switch
            {
                DayOfWeek.Sunday => today.AddDays(-2),
                DayOfWeek.Saturday => today.AddDays(-1),
                _ => today,
            };

            for (var i = 1; i <= workdaysAgo + 1; i++)
            {
                date = date.AddDays(-1);

                while (date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday)
                {
                    date = date.AddDays(-1);
                }
            }

            return date;
        }
    }
}
