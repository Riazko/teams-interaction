using Microsoft.EntityFrameworkCore;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.App.Repositories;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Domain.ValueObjects.Notification;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.App.Services.NotifingServices
{
    public class NotifyAboutGradingPeriodBeganService(
        TeamProjectDbContext dbContext,
        INotificationRepository notificationRepository)
    {
        public async Task NotifyAboutGradingPeriodBeganAsync(CancellationToken cancellationToken)
        {
            var today = DateOnly.FromDateTime(DateTime.Now);

            var iterationIds = await dbContext.Iterations
                .AsNoTracking()
                .Where(x => x.GradingPeriodBeginning == today)
                .Select(x => x.Id)
                .ToListAsync(cancellationToken);

            foreach (var iterationId in iterationIds)
            {
                await ProcessOneIterationAsync(iterationId, cancellationToken);
            }
        }

        private async Task ProcessOneIterationAsync(IterationId iterationId, CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByIterationIdAsync(iterationId, cancellationToken);

            if (projectInstance is null)
            {
                return;
            }

            var iteration = projectInstance.Iterations.Single(x => x.Id == iterationId);

            foreach (var userId in GetCuratorUserIds(projectInstance))
            {
                var msg = $"Пора выставить оценки за итерацию \"{iteration.Title}\". Оценки можно выставить до {iteration.GradingPeriodEnding:dd.MM.yyyy}";

                var notification = new Notification(userId, projectInstance.Id, NotificationType.NOTIFICATION_FOR_CURATOR_THAT_GRADING_PERIOD_BEGAN, msg);

                await notificationRepository.AddAsync(notification, cancellationToken);
            }

            foreach (var userId in GetStudentUserIds(projectInstance))
            {
                var msg = $"Пора оценить всех участников вашей команды по их участию в итерации \"{iteration.Title}\". Вы еще не поставили оценки. Оценки можно выставить до {iteration.GradingPeriodEnding:dd.MM.yyyy}";

                var notification = new Notification(userId, projectInstance.Id, NotificationType.NOTIFICATION_FOR_STUDENT_THAT_GRADING_PERIOD_BEGAN, msg);

                await notificationRepository.AddAsync(notification, cancellationToken);
            }
        }

        private static IEnumerable<UserGuid> GetCuratorUserIds(ProjectInstance instance)
        {
            if (instance.ThematicGroups.Main.CuratorId is not null)
            {
                yield return instance.ThematicGroups.Main.CuratorId;
            }

            foreach (var tGroup in instance.ThematicGroups.Additional)
            {
                if (tGroup.CuratorId is not null)
                {
                    yield return tGroup.CuratorId;
                }
            }
        }

        private static IEnumerable<UserGuid> GetStudentUserIds(ProjectInstance instance)
        {
            return instance
                .GetParticipants()
                .Select(x => x.UserGuid)
                .Distinct();
        }
    }
}
