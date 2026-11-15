using Microsoft.EntityFrameworkCore;
using TeamProject.Platform.Settings;
using TeamProject.Shared;
using TeamProject.Showcase.Data.Entities;
using TeamProject.Showcase.Data.EntityConfigurations;

namespace TeamProject.Showcase.Data
{
    internal class ShowcaseDbContext(
        IPostgresSettings postgresSettings,
        DbContextOptions<ShowcaseDbContext> options,
        IDomainEventDispatcher domainEventDispatcher) : DbContext(options)
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql(postgresSettings.ConnectionString);
        }

        public DbSet<ShowcaseSiteEntity> Showcase { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new ShowcaseTypeEntityConfiguration());
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var result = await base.SaveChangesAsync(cancellationToken);

            await domainEventDispatcher.DispatchAndClearEvents(ChangeTracker.Entries<Entity>().Select(e => e.Entity), cancellationToken);

            return result;
        }
    }
}
