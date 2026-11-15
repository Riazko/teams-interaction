using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TeamProject.Modules.Periods.Storage.Data.Entities;
using TeamProject.Platform.Settings;

namespace TeamProject.Modules.Periods.Storage.Data
{
    internal class PeriodsDbContext(IPostgresSettings postgresSettings, DbContextOptions<PeriodsDbContext> options) : DbContext(options)
    {
        public DbSet<PeriodEntity> Periods { get; private set; }

        // -------------------- overrides -------------------- //

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql(postgresSettings.ConnectionString);

            if (postgresSettings.LogSqlQueries)
            {
                optionsBuilder.LogTo(x => Console.WriteLine($"{x}\n"), LogLevel.Information);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new PeriodEntityConfiguration());
        }
    }
}
