using Microsoft.EntityFrameworkCore;
using System.Text;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Integrations.Notifications.Contract;
using TeamProject.Modules.Users.Contract;
using TeamProject.Platform.Settings;
using TeamProject.Presentation.Scheduler.Services;

namespace TeamProject.App.Services.NotifingServices
{
    public class NotifyAboutProjectProtectionService(
        ILogger<NotifyAboutProjectProtectionService> logger,
        TeamProjectDbContext dbContext,
        IHostingSettings hostingSettings,
        IUsersModule usersModule,
        INotificationService notificationService) : INotifyAboutProjectProtectionService
    {
        public async Task NotifyAboutProjectProtectionAsync(CancellationToken cancellationToken = default)
        {
            var today = DateOnly.FromDateTime(DateTime.Now);
            var createdAtBefore = today.ToDateTime(new TimeOnly(17, 0), DateTimeKind.Utc);

            await NotifyCustomersAndExpertsAsync(createdAtBefore, cancellationToken);
            await NotifyProgramHeadsAndCuratorsAsync(createdAtBefore, cancellationToken);
            await NotifyStudentsAsync(createdAtBefore, cancellationToken);
        }

        private async Task NotifyCustomersAndExpertsAsync(DateTime createdAtBefore, CancellationToken cancellationToken)
        {
            var usersInvites = await dbContext.ProjectInstanceProtectionInvites
                .AsNoTracking()
                .Where(x => !x.SentAt.HasValue)
                .Where(x => x.CreatedAt <= createdAtBefore)
                .Where(x => x.InvitedUserRoleId == UserRoleInProject.Customer || x.InvitedUserRoleId == UserRoleInProject.Expert)
                .GroupBy(x => x.InvitedUserId)
                .ToDictionaryAsync(x => x.Key, x => x.Select(y => y.InstanceId), cancellationToken);

            foreach (var (invitedUserGuid, instanceIds) in usersInvites)
            {
                var invitedPerson = await usersModule.GetPersonByGuidAsync(invitedUserGuid, cancellationToken);

                if (invitedPerson is null)
                {
                    continue;
                }

                List<InviteDetails> detailedUserInvites = [];

                foreach (var instanceId in instanceIds)
                {
                    var details = await GetInviteDetailsAsync(instanceId, cancellationToken);

                    if (details is not null)
                    {
                        detailedUserInvites.Add(details);
                    }
                }

                var invitesGroupedByDate = detailedUserInvites
                    .GroupBy(x => x.Date)
                    .ToDictionary(x => x.Key, x => x.Select(y => y));

                if (0 < invitesGroupedByDate.Count)
                {
                    var sent = true;
                    try
                    {
                        var message = new NotificationMessage("Приглашение на защиту проектов", RenderMessageForCustomerOrExpert(invitesGroupedByDate));

                        await notificationService.NotifyAsync(invitedPerson.Account.Value, message, NotificationChannel.Email, cancellationToken);
                    }
                    catch (Exception ex)
                    {
                        sent = false;
                        logger.LogError(ex, "Failed to send a message to the notification service");
                    }

                    if (sent)
                    {
                        await dbContext.ProjectInstanceProtectionInvites
                            .Where(x => x.InvitedUserId == invitedUserGuid)
                            .Where(x => instanceIds.Contains(x.InstanceId))
                            .ExecuteUpdateAsync(x => x.SetProperty(p => p.SentAt, DateTime.UtcNow), cancellationToken);
                    }
                }
            }
        }

        private async Task NotifyProgramHeadsAndCuratorsAsync(DateTime createdAtBefore, CancellationToken cancellationToken)
        {
            var usersInvites = await dbContext.ProjectInstanceProtectionInvites
                .AsNoTracking()
                .Where(x => !x.SentAt.HasValue)
                .Where(x => x.CreatedAt <= createdAtBefore)
                .Where(x => x.InvitedUserRoleId == UserRoleInProject.ProgramHead || x.InvitedUserRoleId == UserRoleInProject.Curator)
                .GroupBy(x => x.InvitedUserId)
                .ToDictionaryAsync(x => x.Key, x => x.Select(y => y.InstanceId), cancellationToken);

            foreach (var (invitedUserGuid, instanceIds) in usersInvites)
            {
                var invitedPerson = await usersModule.GetPersonByGuidAsync(invitedUserGuid, cancellationToken);

                if (invitedPerson is null)
                {
                    continue;
                }

                List<InviteDetails> detailedUserInvites = [];

                foreach (var instanceId in instanceIds)
                {
                    var details = await GetInviteDetailsAsync(instanceId, cancellationToken);

                    if (details is not null)
                    {
                        detailedUserInvites.Add(details);
                    }
                }

                var invitesGroupedByDate = detailedUserInvites
                    .GroupBy(x => x.Date)
                    .ToDictionary(x => x.Key, x => x.Select(y => y));

                if (0 < invitesGroupedByDate.Count)
                {
                    var sent = true;
                    try
                    {
                        var message = new NotificationMessage("Назначение защиты проектов", RenderMessageForProgramHeadOrCurator(invitesGroupedByDate));

                        await notificationService.NotifyAsync(invitedPerson.Account.Value, message, NotificationChannel.Email | NotificationChannel.MobileApp, cancellationToken);
                    }
                    catch (Exception ex)
                    {
                        sent = false;
                        logger.LogError(ex, "Failed to send a message to the notification service");
                    }

                    if (sent)
                    {
                        await dbContext.ProjectInstanceProtectionInvites
                            .Where(x => x.InvitedUserId == invitedUserGuid)
                            .Where(x => instanceIds.Contains(x.InstanceId))
                            .ExecuteUpdateAsync(x => x.SetProperty(p => p.SentAt, DateTime.UtcNow), cancellationToken);
                    }
                }
            }
        }

        private async Task NotifyStudentsAsync(DateTime createdAtBefore, CancellationToken cancellationToken)
        {
            var usersInvites = await dbContext.ProjectInstanceProtectionInvites
                .AsNoTracking()
                .Where(x => !x.SentAt.HasValue)
                .Where(x => x.CreatedAt <= createdAtBefore)
                .Where(x => x.InvitedUserRoleId == UserRoleInProject.Student)
                .ToListAsync(cancellationToken);

            foreach (var userInvite in usersInvites)
            {
                var invitedPerson = await usersModule.GetPersonByGuidAsync(userInvite.InvitedUserId, cancellationToken);

                if (invitedPerson is null)
                {
                    continue;
                }

                var detailedUserInvite = await GetInviteDetailsAsync(userInvite.InstanceId, cancellationToken);

                if (detailedUserInvite is not null)
                {
                    var sent = true;
                    try
                    {
                        var message = new NotificationMessage("Назначение защиты проекта", RenderMessageForStudent(detailedUserInvite));

                        await notificationService.NotifyAsync(invitedPerson.Account.Value, message, NotificationChannel.Email | NotificationChannel.MobileApp, cancellationToken);
                    }
                    catch (Exception ex)
                    {
                        sent = false;
                        logger.LogError(ex, "Failed to send a message to the notification service");
                    }

                    if (sent)
                    {
                        await dbContext.ProjectInstanceProtectionInvites
                            .Where(x => x.InvitedUserId == userInvite.InvitedUserId)
                            .Where(x => x.InstanceId == userInvite.InstanceId)
                            .ExecuteUpdateAsync(x => x.SetProperty(p => p.SentAt, DateTime.UtcNow), cancellationToken);
                    }
                }
            }
        }

        private string RenderMessageForCustomerOrExpert(Dictionary<DateOnly, IEnumerable<InviteDetails>> invitesGroupedByDate)
        {
            var onlyOneProject = (1 == invitesGroupedByDate.Count) && (1 == invitesGroupedByDate.First().Value.Count());

            var sb = new StringBuilder();

            sb.AppendLine("<p>{{'Уважаемый' if male else 'Уважаемая'}} {{polite_name}}.</p>");
            sb.AppendLine("<p></p>");

            if (onlyOneProject)
            {
                sb.AppendLine("<p>Приглашаем Вас войти в состав экспертной комиссии для оценки итоговых результатов студенческой команды по проекту, в котором Вы выступили Заказчиком/Экспертом.</p>");
            }
            else
            {
                sb.AppendLine("<p>Приглашаем Вас войти в состав экспертной комиссии для оценки итоговых результатов студенческих команд по проектам, в которых Вы выступили Заказчиком/Экспертом.</p>");
            }

            var dates = invitesGroupedByDate.Keys.OrderBy(x => x);

            foreach (var date in dates)
            {
                var protections = invitesGroupedByDate[date];

                sb.AppendLine($"<p><strong>{date.ToString("dd.MM.yyyy")}</strong></p>");
                sb.AppendLine("<ul>");

                foreach (var protection in protections)
                {
                    sb.AppendLine("<li>");
                    sb.AppendLine($"<p>Проект <a href=\"{GetProtectionFeedbackPageUrl(protection.InstanceId)}\">{protection.ProjectTitle}</a>, реализованный командой №{protection.TeamNumber}</p>");
                    sb.AppendLine($"<p>Время, дата, место проведения: {date.ToString("dd.MM.yyyy")}, {protection.Beginning.ToString("HH:mm")} - {protection.Ending.ToString("HH:mm")}; {protection.Format} ({protection.Location})</p>");

                    if (protection.Curator is not null)
                    {
                        if (!string.IsNullOrEmpty(protection.Curator.Email))
                        {
                            sb.AppendLine($"<p>Куратор проекта: {protection.Curator.Name} (<a href=\"mailto:{protection.Curator.Email}\">{protection.Curator.Email}</a>)</p>");
                        }
                        else
                        {
                            sb.AppendLine($"<p>Куратор проекта: {protection.Curator.Name}</p>");
                        }
                    }

                    sb.AppendLine("</li>");
                }
                sb.AppendLine("</ul>");
            }

            if (onlyOneProject)
            {
                sb.AppendLine("<p>По итогам защиты просим Вас оценить проект через онлайн форму “Оценка результатов проекта”, дать обратную связь команде и выделить особо отличившихся студентов, в том числе для дальнейшей совместной работы.</p>");
            }
            else
            {
                sb.AppendLine("<p>По итогам защиты просим Вас оценить проекты через онлайн форму “Оценка результатов проекта”, дать обратную связь командам и выделить особо отличившихся студентов, в том числе для дальнейшей совместной работы.</p>");
            }

            sb.AppendLine("<p>Предварительно с результатами проектов Вы можете ознакомиться посредством онлайн формы “Оценка результатов проекта”. Вход в сервис осуществляется по вашему логину и паролю от Личного кабинета партнера УрФУ (<a href=\"https://partner.urfu.ru\">partner.urfu.ru</a>)</p>");

            sb.AppendLine("<p><em>Это сообщение отправлено автоматически и не требует ответа.</em></p>");

            return sb.ToString();
        }

        private string RenderMessageForProgramHeadOrCurator(Dictionary<DateOnly, IEnumerable<InviteDetails>> invitesGroupedByDate)
        {
            var onlyOneProject = (1 == invitesGroupedByDate.Count) && (1 == invitesGroupedByDate.First().Value.Count());

            var sb = new StringBuilder();

            sb.AppendLine("<p>{{'Уважаемый' if male else 'Уважаемая'}} {{polite_name}}.</p>");
            sb.AppendLine("<p></p>");

            if (onlyOneProject)
            {
                sb.AppendLine("<p>В проекте с вашим участием назначена защита.</p>");
            }
            else
            {
                sb.AppendLine("<p>В проектах с вашим участием назначены защиты.</p>");
            }

            var dates = invitesGroupedByDate.Keys.OrderBy(x => x);

            foreach (var date in dates)
            {
                var protections = invitesGroupedByDate[date];

                sb.AppendLine($"<p><strong>{date.ToString("dd.MM.yyyy")}</strong></p>");
                sb.AppendLine("<ul>");

                foreach (var protection in protections)
                {
                    sb.AppendLine("<li>");
                    sb.AppendLine($"<p>Проект <a href=\"{GetProtectionPageUrl(protection.InstanceId)}\">{protection.ProjectTitle}</a>, реализованный командой №{protection.TeamNumber}</p>");
                    sb.AppendLine($"<p>Время, дата, место проведения: {date.ToString("dd.MM.yyyy")}, {protection.Beginning.ToString("HH:mm")} - {protection.Ending.ToString("HH:mm")}; {protection.Format} ({protection.Location})</p>");
                    sb.AppendLine("</li>");
                }
                sb.AppendLine("</ul>");
            }

            sb.AppendLine("<p><em>Это сообщение отправлено автоматически и не требует ответа.</em></p>");

            return sb.ToString();
        }

        private string RenderMessageForStudent(InviteDetails protection)
        {
            var sb = new StringBuilder();

            sb.AppendLine("<p>{{'Уважаемый' if male else 'Уважаемая'}} {{polite_name}}.</p>");
            sb.AppendLine("<p></p>");

            sb.AppendLine($"<p>Защита Вашей команды по проекту <a href=\"{GetProtectionPageUrl(protection.InstanceId)}\">{protection.ProjectTitle}</a> назначена на {protection.Date.ToString("dd.MM.yyyy")} в {protection.Beginning.ToString("HH:mm")} - {protection.Ending.ToString("HH:mm")}. Защита состоится {protection.Format} ({protection.Location}).</p>");

            sb.AppendLine("<p><em>Это сообщение отправлено автоматически и не требует ответа.</em></p>");

            return sb.ToString();
        }

        private record InviteDetails
        {
            public InstanceId InstanceId { get; init; } = null!;
            public string ProjectTitle { get; init; } = null!;
            public int TeamNumber { get; init; }
            public DateOnly Date { get; init; }
            public TimeOnly Beginning { get; init; }
            public TimeOnly Ending { get; init; }
            public string Format { get; init; } = null!;
            public string Location { get; init; } = null!;
            public CuratorDTO? Curator { get; init; }
        }

        private record CuratorDTO(string Name, string? Email);

        private string GetProtectionFeedbackPageUrl(InstanceId instanceId) => $"{hostingSettings.ApiBaseUrl}/#/{instanceId}/feedback";
        private string GetProtectionPageUrl(InstanceId instanceId) => $"{hostingSettings.ApiBaseUrl}/#/{instanceId}/meetings/protection";

        private async Task<InviteDetails?> GetInviteDetailsAsync(InstanceId instanceId, CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(instanceId, cancellationToken);

            if (projectInstance is null)
            {
                return null;
            }

            var protection = projectInstance.GetProtection();
            
            if (!await protection.ExistsAsync(cancellationToken))
            {
                return null;
            }

            CuratorDTO? curator = null;

            if (projectInstance.ThematicGroups.Main.CuratorId is not null)
            {
                var person = await projectInstance.ThematicGroups.Main.GetCuratorAsync(cancellationToken);

                if (person is not null)
                {
                    curator = new CuratorDTO(person.FullName, person.ExternalEmailAddress?.ToString());
                }
            }

            var protectionDetails = await protection.GetDetailsAsync(cancellationToken);

            return new InviteDetails()
            {
                InstanceId = projectInstance.Id,
                ProjectTitle = projectInstance.Project.Title,
                TeamNumber = projectInstance.Number.Value,
                Date = protectionDetails.Date,
                Beginning = protectionDetails.TimeRange.Beginning,
                Ending = protectionDetails.TimeRange.Ending,
                Location = protectionDetails.Location,
                Format = protectionDetails.Online ? "онлайн" : "очно",
                Curator = curator,
            };
        }
    }
}
