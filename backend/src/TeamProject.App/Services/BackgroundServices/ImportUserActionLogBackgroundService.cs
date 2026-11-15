//using Microsoft.EntityFrameworkCore;
//using Npgsql;
//using System.Text;
//using System.Text.RegularExpressions;
//using TeamProject.App.Configuration.Maintenance;
//using TeamProject.App.Infrastructure.DB.Data;
//using TeamProject.Core.Domain.Entities;

namespace TeamProject.App.Services.BackgroundServices
{
    /// <summary>
    /// Импорт логов действий пользователей в БД
    /// </summary>
    internal class ImportUserActionLogBackgroundService : BackgroundService
        //(
        //IConfiguration configuration,
        //IServiceProvider serviceProvider,
        //MaintenanceMode maintenanceMode,
        //ILogger<ImportUserActionLogBackgroundService> logger) : BackgroundService
    {
        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            //await ExecuteInternalAsync(stoppingToken);

            return Task.CompletedTask;
        }

        //private async Task ExecuteInternalAsync(CancellationToken cancellationToken)
        //{
        //    logger.LogInformation("Импорт логов действий пользователей запущен...");

        //    using var scope = serviceProvider.CreateScope();
        //    var dbContext = scope.ServiceProvider.GetRequiredService<TeamProjectDbContext>();

        //    maintenanceMode.Enabled = true;

        //    try
        //    {
        //        await ProcessLogFilesAsync(dbContext, cancellationToken);

        //        logger.LogInformation("Импорт логов действий пользователей завершен!");
        //        maintenanceMode.Enabled = false;
        //    }
        //    catch (Exception ex)
        //    {
        //        logger.LogError(ex, "Критическая ошибка при импорте логов действий пользователей!");
        //    }
        //}

        //private async Task ProcessLogFilesAsync(TeamProjectDbContext dbContext, CancellationToken cancellationToken)
        //{
        //    var logRootPath = configuration.GetValue<string>("LOG_PATH") ?? throw new ApplicationException("LOG_PATH is null");

        //    var actionLogPath = Path.Combine(logRootPath, "action");

        //    var fileCounter = 1;
        //    string logFileName;
        //    string logFilePath;

        //    while (true)
        //    {
        //        logFileName = $"action_{fileCounter}.log";
        //        logFilePath = Path.Combine(actionLogPath, logFileName);

        //        if (!File.Exists(logFilePath))
        //        {
        //            logFileName = $"action_{fileCounter:D3}.log";
        //            logFilePath = Path.Combine(actionLogPath, logFileName);

        //            if (!File.Exists(logFilePath))
        //            {
        //                break;
        //            }
        //        }

        //        await ProcessOneLogFile(dbContext, logFilePath, cancellationToken);

        //        fileCounter++;
        //    }

        //    logFileName = $"action.log";
        //    logFilePath = Path.Combine(actionLogPath, logFileName);

        //    if (File.Exists(logFilePath))
        //    {
        //        await ProcessOneLogFile(dbContext, logFilePath, cancellationToken);
        //    }
        //}

        //private static async Task ProcessOneLogFile(TeamProjectDbContext dbContext, string path, CancellationToken cancellationToken = default)
        //{
        //    dbContext.ChangeTracker.AutoDetectChangesEnabled = false;

        //    long lineCounter = 0;

        //    var logEntries = new List<UserAction>();

        //    foreach (string line in File.ReadLines(path))
        //    {
        //        string pattern = @"^(?<date>\d{4}-\d{2}-\d{2}) (?<time>\d{2}:\d{2}:\d{2}\.\d{4}) \[(?<level>\w+)\] (?<message>.+)$";

        //        Match match = Regex.Match(line, pattern);

        //        if (match.Success)
        //        {
        //            var date = DateOnly.ParseExact(match.Groups["date"].Value, "yyyy-MM-dd");
        //            var time = TimeOnly.ParseExact(match.Groups["time"].Value, "HH:mm:ss.ffff");

        //            var createdAt = new DateTime(date, time, DateTimeKind.Utc);
        //            var message = match.Groups["message"].Value;

        //            logEntries.Add(new UserAction(createdAt, message));

        //            lineCounter++;
        //        }
        //        else
        //        {
        //            Console.WriteLine($"INVALID LOG FORMAT:");
        //            Console.WriteLine(line);
        //        }

        //        if (lineCounter % 100 == 0)
        //        {
        //            await ExecuteRawInsertBatchAsync(dbContext, logEntries);
        //            logEntries.Clear();
        //        }
        //    }

        //    await ExecuteRawInsertBatchAsync(dbContext, logEntries);

        //    File.Move(path, $"{path}.processed"); // при следующем запуске файл не будет обработан

        //    Console.WriteLine($"Log file [{path}]: обработано {lineCounter} строк");
        //}

        //private static async Task ExecuteRawInsertBatchAsync(TeamProjectDbContext dbContext, List<UserAction> batch)
        //{
        //    if (batch.Count == 0)
        //    {
        //        return;
        //    }

        //    var sqlBuilder = new StringBuilder();
        //    sqlBuilder.Append("INSERT INTO \"user_action\" (\"created_at\", \"description\") VALUES ");

        //    var parameters = new List<NpgsqlParameter>();

        //    for (int i = 0; i < batch.Count; i++)
        //    {
        //        // Создаем уникальные имена параметров для каждой строки: @c0, @m0, @c1, @m1...
        //        string createdAtParam = $"@c{i}";
        //        string messageParam = $"@m{i}";

        //        sqlBuilder.Append($"({createdAtParam}, {messageParam})");

        //        if (i < batch.Count - 1)
        //        {
        //            sqlBuilder.Append(", ");
        //        }

        //        parameters.Add(new NpgsqlParameter(createdAtParam, batch[i].CreatedAt));
        //        parameters.Add(new NpgsqlParameter(messageParam, batch[i].Description));
        //    }

        //    // Выполняем напрямую через подключение EF Core
        //    string sql = sqlBuilder.ToString();
        //    await dbContext.Database.ExecuteSqlRawAsync(sql, parameters.ToArray());
        //}
    }
}
