using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TeamProject.Modules.Protections.Storage.Data.Entities;
using TeamProject.Platform.Settings;

namespace TeamProject.Modules.Protections.Storage.Data
{
    internal class ProjectProtectionDbContext(IPostgresSettings postgresSettings, DbContextOptions<ProjectProtectionDbContext> options) : DbContext(options)
    {
        public DbSet<ProtectionEntity> Protections { get; private set; }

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
            modelBuilder.ApplyConfiguration(new ProtectionEntityConfiguration());
        }
    }
}
