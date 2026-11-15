using DbUp;
using System.Reflection;
using TeamProject.Platform.Settings;

namespace TeamProject.App.Infrastructure
{
    public static class DbMigrator
    {
        public static void Run(IPostgresSettings postgresSettings)
        {
            var upgrader = DeployChanges.To
                .PostgresqlDatabase(postgresSettings.ConnectionString)
                .WithScriptsEmbeddedInAssembly(Assembly.GetExecutingAssembly())
                .LogToConsole()
                .JournalToPostgresqlTable("public", "completed_schema_migration")
                .WithExecutionTimeout(TimeSpan.FromDays(1))
                .Build();

            EnsureDatabase.For.PostgresqlDatabase(postgresSettings.ConnectionString);

            var result = upgrader.PerformUpgrade();

            if (!result.Successful)
            {
                throw new Exception($"Миграция БД провалилась: {result.Error}");
            }
        }
    }
}
