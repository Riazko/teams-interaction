using Microsoft.EntityFrameworkCore;
using System.Text;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Integrations.Notifications.Contract;
using TeamProject.Modules.Users.Contract;
using TeamProject.Platform.Settings;
using TeamProject.Presentation.Scheduler.Services;

namespace TeamProject.App.Services.BackgroundServices
{
    public class NotifyProgramHeadsService(
        IHostingSettings hostingSettings,
        TeamProjectDbContext dbContext,
        IUsersModule usersModule,
        INotificationService notificationService,
        ILogger<NotifyProgramHeadsService> logger) : INotifyProgramHeadsService
    {
        private record ProjectInstanceSite(InstanceId InstanceId, string ProjectTitle);

        public async Task NotifyProgramHeads(CancellationToken cancellationToken = default)
        {
            Dictionary<UserGuid, List<ProjectInstanceSite>> userProjectInstances = [];

            var projectInstanceIds = await dbContext.ProjectInstances
                .AsNoTracking()
                .Where(x => x.ApprovedByCurator)
                .Where(x => !x.AutoPublished)
                .Where(x => !x.SentToCustomer)
                .Where(x => !x.ProgramHeadHasBeenNotified)
                .Select(x => x.Id)
                .ToListAsync(cancellationToken);

            foreach (var projectInstanceId in projectInstanceIds)
            {
                try
                {
                    var projectInstance = await dbContext.GetProjectInstanceByIdAsync(projectInstanceId, cancellationToken);

                    if (projectInstance is null) continue;

                    var site = new ProjectInstanceSite(projectInstance.Id, projectInstance.ProjectTitleForSite!);

                    if (projectInstance.ThematicGroups.Main.Program.ManagerId is not null)
                    {
                        if (userProjectInstances.TryGetValue(projectInstance.ThematicGroups.Main.Program.ManagerId, out var instanceIds))
                        {
                            instanceIds.Add(site);
                        }
                        else
                        {
                            userProjectInstances.Add(projectInstance.ThematicGroups.Main.Program.ManagerId, [site]);
                        }
                    }

                    foreach (var userId in projectInstance.ThematicGroups.Main.Program.AssistantIds)
                    {
                        if (userProjectInstances.TryGetValue(userId, out var instanceIds))
                        {
                            instanceIds.Add(site);
                        }
                        else
                        {
                            userProjectInstances.Add(userId, [site]);
                        }
                    }
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Failed to add notification for project instance {}", projectInstanceId);
                }

                dbContext.ChangeTracker.Clear();
            }

            var usernameProjectInstances = await ProcessUsersAsync(userProjectInstances, cancellationToken);

            foreach (var item in usernameProjectInstances)
            {
                await NotifyAsync(item.Key, item.Value, cancellationToken);
            }
        }

        private async Task<Dictionary<AccountName, List<ProjectInstanceSite>>> ProcessUsersAsync(Dictionary<UserGuid, List<ProjectInstanceSite>> items, CancellationToken cancellationToken)
        {
            Dictionary<AccountName, List<ProjectInstanceSite>> result = [];

            foreach (var item in items)
            {
                var person = await usersModule.GetPersonByGuidAsync(item.Key, cancellationToken);

                if (person is not null)
                {
                    result.Add(person.Account, item.Value);
                }
            }

            return result;
        }

        private async Task NotifyAsync(AccountName username, List<ProjectInstanceSite> sites, CancellationToken cancellationToken)
        {
            if (sites.Count == 0) return;

            try
            {
                var notification = new NotificationMessage("Согласование визитных карточек", BuildMessage(sites));
                await notificationService.NotifyAsync(username.Value, notification, NotificationChannel.Email, cancellationToken);

                var projectInstanceIds = sites.Select(x => x.InstanceId);

                await dbContext.ProjectInstances
                    .Where(x => projectInstanceIds.Contains(x.Id))
                    .ExecuteUpdateAsync(x => x.SetProperty(y => y.ProgramHeadHasBeenNotified, y => true), cancellationToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to notify user {}", username);
            }
        }

        private string BuildMessage(List<ProjectInstanceSite> sites)
        {
            StringBuilder sb = new();

            foreach (var site in sites)
            {
                sb.Append($"<li><a href=\"{hostingSettings.ApiBaseUrl}/#/{site.InstanceId.ToString()}/rating/report\" target=\"_blank\">{site.ProjectTitle}</a></li>");
            }

            return
                "<p>Добрый день, {{ polite_name }}</p>" +
                "<p>На согласование для Витрины лучших проектов вам отправлены визитки:</p>" +
                "<ul>" + sb.ToString() + "</ul>" +
                "<p>Выберите достойных представлять вашу образовательную программу перед абитуриентами, их родителями, и организациями-партнерами:</p>" +
                "<ol>" +
                    "<li>Проверьте и скорректируйте визитку (кнопка «Предпросмотр» покажет, как она будет выглядеть на витрине)</li>" +
                    "<li>Добавьте свой комментарий о профессиональных навыках, полученных студентами.</li>" +
                    "<li>Добавьте отзыв организации партнера — это значительно повышает интерес к проекту. Для проектов с внешним заказчиком: Свяжитесь с ним для оперативного получения отзыва (Сервис также пришлет ему уведомление). Для внутренних проектов УрФУ: можете привлечь отраслевого эксперта и внести его отзыв в поля формы.</li>" +
                "</ol>" +
                "<p>Показывайте лучшее! Привлекайте таланты!</p>" +
                "<p>Отдел организации проектного обучения<br />Тел. +7 (343) 375-93-76<br />e-mail: project@urfu.ru</p>" +
                "<p><em>Это сообщение отправлено автоматически и не требует ответа.</em></p>";
        }
    }
}
