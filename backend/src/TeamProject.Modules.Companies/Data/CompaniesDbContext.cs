using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TeamProject.Platform.Settings;

namespace TeamProject.Modules.Companies.Data
{
    internal class CompaniesDbContext(IPostgresSettings postgresSettings, DbContextOptions<CompaniesDbContext> options) : DbContext(options)
    {
        /// <summary>
        /// Организации
        /// </summary>
        public DbSet<CompanyEntity> Companies { get; set; }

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
            modelBuilder.ApplyConfiguration(new CompanyEntityConfiguration());
        }
    }
}
