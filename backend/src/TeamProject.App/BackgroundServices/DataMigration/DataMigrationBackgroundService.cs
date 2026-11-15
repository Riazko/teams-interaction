using Npgsql;

namespace TeamProject.App.BackgroundServices.DataMigration
{
    public class DataMigrationBackgroundService(
        IServiceProvider serviceProvider,
        IHostApplicationLifetime lifetime,
        ILogger<DataMigrationBackgroundService> logger) : BackgroundService
    {
        public record MigrationStateDto(string Status);

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var tcs = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            using var registration = lifetime.ApplicationStarted.Register(tcs.SetResult);
            await tcs.Task;

            using var scope = serviceProvider.CreateScope();
            var migrations = scope.ServiceProvider.GetServices<IDataMigration>().ToList();
            var dataSource = scope.ServiceProvider.GetRequiredService<NpgsqlDataSource>();

            await using var dbConnection = await dataSource.OpenConnectionAsync(stoppingToken);

            foreach (var migration in migrations)
            {
                if (stoppingToken.IsCancellationRequested)
                {
                    break;
                }

                var logPrefix = $"Миграция данных {migration.Id}";
                var isSuccess = false;

                try
                {
                    if (await IsExecuted(dbConnection, migration.Id, stoppingToken))
                    {
                        continue;
                    }

                    try
                    {
                        logger.LogInformation("{logPrefix}: запуск...", logPrefix);

                        isSuccess = await migration.ExecuteAsync(stoppingToken);
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, "{logPrefix}: ошибка при выполнении", logPrefix);
                    }

                    await OnComplete(dbConnection, migration.Id, isSuccess, stoppingToken);

                    if (isSuccess)
                    {
                        logger.LogInformation("{logPrefix}: успешно завершена", logPrefix);
                    }
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "{logPrefix}: критическая ошибка", logPrefix);
                }
            }
        }

        private static async Task<bool> IsExecuted(NpgsqlConnection dbConnection, string migrationId, CancellationToken cancellationToken = default)
        {
            await using var cmd = dbConnection.CreateCommand();

            cmd.CommandText = $@"SELECT ""status"" FROM ""completed_data_migration"" WHERE ""id"" = @id";

            cmd.Parameters.AddWithValue("id", migrationId);

            var result = await cmd.ExecuteScalarAsync(cancellationToken);

            return result is not null && result is not DBNull && result.ToString() == STATUS_SUCCESS;
        }

        private static async Task OnComplete(NpgsqlConnection dbConnection, string migrationId, bool isSuccess, CancellationToken cancellationToken = default)
        {
            await using var cmd = dbConnection.CreateCommand();

            cmd.CommandText =
                @"INSERT INTO ""completed_data_migration"" (""id"", ""status"", ""created_at"") " +
                @"VALUES (@id, @status, NOW()) " +
                @"ON CONFLICT (""id"") DO " +
                @"UPDATE SET ""status"" = EXCLUDED.""status"", ""created_at"" = EXCLUDED.""created_at""";

            cmd.Parameters.AddWithValue("id", migrationId);
            cmd.Parameters.AddWithValue("status", isSuccess ? STATUS_SUCCESS : STATUS_FAILURE);

            await cmd.ExecuteNonQueryAsync(cancellationToken);
        }

        private const string STATUS_SUCCESS = "success";
        private const string STATUS_FAILURE = "failure";
    }
}
