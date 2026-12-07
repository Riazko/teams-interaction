using System.Net;
using Npgsql;
using TeamProject.Integrations.Notifications.Contract;

namespace TeamProject.App.Services.BackgroundServices
{
    internal sealed class TaskAssignmentEmailWorker(
        NpgsqlDataSource dataSource,
        INotificationService notifications,
        IConfiguration configuration,
        ILogger<TaskAssignmentEmailWorker> logger) : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var timer = new PeriodicTimer(TimeSpan.FromSeconds(10));
            var projectEmailsEnabled = configuration.GetValue<bool>("PROJECT_EMAIL_NOTIFICATIONS_ENABLED");
            var nextReminderScan = DateTimeOffset.MinValue;
            do
            {
                try
                {
                    if (projectEmailsEnabled && DateTimeOffset.UtcNow >= nextReminderScan)
                    {
                        using var schedule = dataSource.CreateCommand("""
                            INSERT INTO task_assignment_email_outbox (recipient_id, subject, message, reminder_key)
                            SELECT recipient_id, subject, message, reminder_key FROM project_email_reminders
                            ON CONFLICT (reminder_key, recipient_id) DO NOTHING
                            """);
                        await schedule.ExecuteNonQueryAsync(stoppingToken);
                        nextReminderScan = DateTimeOffset.UtcNow.AddMinutes(1);
                    }

                    using var recover = dataSource.CreateCommand("""
                        UPDATE task_assignment_email_outbox
                        SET status = 'uncertain', updated_at = now()
                        WHERE status = 'sending' AND updated_at < now() - interval '5 minutes'
                        """);
                    await recover.ExecuteNonQueryAsync(stoppingToken);

                    for (var processed = 0; processed < 20 && !stoppingToken.IsCancellationRequested; processed++)
                    {
                        if (!await ProcessNextAsync(projectEmailsEnabled, stoppingToken))
                        {
                            break;
                        }
                    }
                }
                catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
                {
                    logger.LogError("Task assignment email worker failed ({ErrorType})", exception.GetType().Name);
                }
            }
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }

        private async Task<bool> ProcessNextAsync(bool projectEmailsEnabled, CancellationToken cancellationToken)
        {
            using var claim = dataSource.CreateCommand("""
                WITH candidate AS (
                    SELECT id FROM task_assignment_email_outbox
                    WHERE status = 'pending' AND next_attempt_at <= now()
                      AND ($1 OR recipient_id IS NULL)
                    ORDER BY next_attempt_at, id
                    LIMIT 1 FOR UPDATE SKIP LOCKED
                ), claimed AS (
                    UPDATE task_assignment_email_outbox AS item
                    SET status = 'sending', attempts = attempts + 1, updated_at = now()
                    FROM candidate WHERE item.id = candidate.id
                    RETURNING item.*
                )
                SELECT claimed.id, claimed.attempts, COALESCE(recipient.username, usr.username),
                       task.title, task.end_date, claimed.subject, claimed.message,
                       COALESCE(recipient.fullname, usr.fullname), task.description, author.fullname, claimed.link_path
                FROM claimed
                LEFT JOIN pe_task AS task ON task.id = claimed.task_id
                    AND task.executor_id = claimed.participant_id AND NOT task.deleted
                    AND task.status IS DISTINCT FROM 3
                    AND (task.end_date IS NULL OR task.end_date >= (now() AT TIME ZONE 'Asia/Yekaterinburg')::date)
                LEFT JOIN pe_member AS participant ON participant.id = task.executor_id AND NOT participant.deleted
                LEFT JOIN "user" AS usr ON usr.person_id = participant.user_guid
                    AND claimed.created_at >= now() - interval '24 hours'
                    AND NOT EXISTS (
                        SELECT 1 FROM task_assignment_email_outbox AS newer
                        WHERE newer.task_id = claimed.task_id AND newer.recipient_id IS NULL AND newer.id > claimed.id
                    )
                LEFT JOIN "user" AS author ON author.person_id = task.creator_id
                LEFT JOIN "user" AS recipient ON recipient.person_id = claimed.recipient_id
                    AND claimed.created_at >= now() - interval '24 hours'
                    AND (claimed.meeting_id IS NULL OR EXISTS (
                        SELECT 1 FROM pe_event AS meeting
                        WHERE meeting.id = claimed.meeting_id AND NOT meeting.deleted
                          AND claimed.recipient_id = ANY(meeting.participant_ids)
                          AND meeting.begin_date + meeting.begin_time >= now() AT TIME ZONE 'Asia/Yekaterinburg'
                    ))
                    AND (claimed.reminder_key IS NULL OR EXISTS (
                        SELECT 1 FROM project_email_reminders AS reminder
                        WHERE reminder.reminder_key = claimed.reminder_key AND reminder.recipient_id = claimed.recipient_id
                    ))
                """);
            claim.Parameters.AddWithValue(projectEmailsEnabled);

            long id;
            int attempts;
            string? account;
            string? title;
            DateOnly? deadline;
            string? subject;
            string? message;
            string? fullName;
            string? description;
            string? author;
            string? linkPath;
            await using (var row = await claim.ExecuteReaderAsync(cancellationToken))
            {
                if (!await row.ReadAsync(cancellationToken))
                {
                    return false;
                }

                id = row.GetInt64(0);
                attempts = row.GetInt32(1);
                account = row.IsDBNull(2) ? null : row.GetString(2);
                title = row.IsDBNull(3) ? null : row.GetString(3);
                deadline = row.IsDBNull(4) ? null : row.GetFieldValue<DateOnly>(4);
                subject = row.IsDBNull(5) ? null : row.GetString(5);
                message = row.IsDBNull(6) ? null : row.GetString(6);
                fullName = row.IsDBNull(7) ? null : row.GetString(7);
                description = row.IsDBNull(8) ? null : row.GetString(8);
                author = row.IsDBNull(9) ? null : row.GetString(9);
                linkPath = row.IsDBNull(10) ? null : row.GetString(10);
            }

            var status = "skipped";
            HttpStatusCode? httpStatus = null;
            if (!string.IsNullOrWhiteSpace(account) && (title is not null || message is not null))
            {
                if (message is null)
                {
                    var due = deadline is null ? "" : $" Срок выполнения — {deadline:dd.MM.yyyy}.";
                    var details = string.IsNullOrWhiteSpace(description) ? "" : $" Описание: {description}.";
                    var createdBy = string.IsNullOrWhiteSpace(author) ? "" : $" Автор задачи: {author}.";
                    message = $"Вам назначена задача «{title}».{due}{details}{createdBy} Откройте СВПК и проверьте детали задачи.";
                }

                if (!string.IsNullOrWhiteSpace(fullName))
                {
                    message = $"Здравствуйте, {fullName}! {message}";
                }

                var content = WebUtility.HtmlEncode(message);
                if (linkPath is not null && Uri.TryCreate(configuration["BASE_URL"], UriKind.Absolute, out var baseUrl)
                    && baseUrl.Scheme is "http" or "https")
                {
                    var target = WebUtility.HtmlEncode(baseUrl.ToString().TrimEnd('/') + linkPath);
                    content += $" <a href=\"{target}\">Открыть задачу</a>.";
                }

                using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                timeout.CancelAfter(TimeSpan.FromSeconds(15));
                try
                {
                    await notifications.NotifyAsync(account, new NotificationMessage(subject ?? "Вам назначена задача в СВПК",
                            content),
                        NotificationChannel.Email, timeout.Token);
                    status = "accepted";
                }
                catch (HttpRequestException exception) when (exception.StatusCode is { } code)
                {
                    httpStatus = code;
                    status = code == HttpStatusCode.TooManyRequests && attempts < 3
                        ? "pending"
                        : (int)code >= 500 ? "uncertain" : "failed";
                }
                catch (Exception)
                {
                    // The provider may already have accepted the request. Do not retry blindly.
                    status = "uncertain";
                }
            }

            using var update = dataSource.CreateCommand("""
                UPDATE task_assignment_email_outbox
                SET status = $1, updated_at = now(), next_attempt_at = now() + interval '5 minutes'
                WHERE id = $2 AND status = 'sending'
                """);
            update.Parameters.AddWithValue(status);
            update.Parameters.AddWithValue(id);
            await update.ExecuteNonQueryAsync(CancellationToken.None);
            logger.LogInformation("Task assignment email {OutboxId}: {Status}, attempt {Attempt}, HTTP {HttpStatus}",
                id, status, attempts, (int?)httpStatus);
            return true;
        }
    }
}
