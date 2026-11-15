using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TeamProject.Platform.Settings;

namespace TeamProject.Infrastructure.FeatureFlags.Data
{
    internal class FeatureFlagDbContext(IPostgresSettings postgresSettings, DbContextOptions<FeatureFlagDbContext> options) : DbContext(options)
    {
        /// <summary>
        /// Фиче-флаги
        /// </summary>
        public DbSet<FeatureFlagEntity>  FeatureFlags { get; set; }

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
            modelBuilder.ApplyConfiguration(new FeatureFlagEntityConfiguration());
        }
    }
}
