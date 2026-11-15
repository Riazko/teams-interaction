using Microsoft.EntityFrameworkCore;
using TeamProject.Domain.ValueObjects.EduProgram;
using TeamProject.Domain.ValueObjects.Organization;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Platform.Settings;
using TeamProject.Projects.Domain.Entities;
using TeamProject.Projects.Domain.Interfaces;
using TeamProject.Projects.Infrastructure.DB.EntityConfiguration;
using TeamProject.Shared;

namespace TeamProject.Projects.Infrastructure.DB.DbContexts
{
    public class ProjectsDbContext(
        IPostgresSettings postgresSettings,
        DbContextOptions<ProjectsDbContext> options,
        IDomainEventDispatcher domainEventDispatcher) : DbContext(options), IProjectRepository
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql(postgresSettings.ConnectionString);
        }

        public DbSet<ProjectEntity> Projects { get; set; }
        private DbSet<ProjectExpertEntity> ProjectExperts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new ProjectConfiguration());
            modelBuilder.ApplyConfiguration(new ProjectThematicGroupConfiguration());
            modelBuilder.ApplyConfiguration(new ProjectExpertConfiguration());
            modelBuilder.ApplyConfiguration(new ProjectExtraProgramConfiguration());
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            foreach (var entry in ChangeTracker.Entries<ProjectEntity>().Where(x => x.State == EntityState.Modified))
            {
                entry.Property("UpdatedAt").CurrentValue = DateTime.UtcNow;
            }

            var result = await base.SaveChangesAsync(cancellationToken);

            await domainEventDispatcher.DispatchAndClearEvents(ChangeTracker.Entries<Entity>().Select(e => e.Entity), cancellationToken);

            return result;
        }

        public void Add(ProjectEntity entity) => Projects.Add(entity);
        public void Remove(ProjectEntity entity) => Projects.Remove(entity);

        public Task<ProjectEntity?> GetByIdAsync(ProjectId id, CancellationToken cancellationToken = default)
        {
            return Projects
                .Include(x => x.ThematicGroups)
                .Include(x => x.ProjectExperts)
                .Include(x => x.ExtraProgram)
                .Where(x => x.Id == id)
                .AsSplitQuery()
                .SingleOrDefaultAsync(cancellationToken);
        }

        public async Task<ProjectEntity?> GetByThematicGroupIdAsync(ThematicGroupId thematicGroupId, CancellationToken cancellationToken = default)
        {
            var projectId = await Projects
                .AsNoTracking()
                .Include(x => x.ThematicGroups)
                .Where(x => x.ThematicGroups.Any(tg => tg.Id == thematicGroupId))
                .Select(x => x.Id)
                .SingleOrDefaultAsync(cancellationToken);

            if (projectId is null)
            {
                return null;
            }

            return await GetByIdAsync(projectId, cancellationToken);
        }

        public async Task<IEnumerable<ProjectId>> GetProjectIdsByCustomerOrgIdAsync(OrganizationId organizationId, CancellationToken cancellationToken = default)
        {
            return await Projects
                .AsNoTracking()
                .Where(x => x.CustomerOrganizationId == organizationId)
                .Select(x => x.Id)
                .ToArrayAsync(cancellationToken);
        }

        public async Task<IEnumerable<ProjectId>> GetProjectIdsByExpertOrgIdAsync(OrganizationId organizationId, CancellationToken cancellationToken = default)
        {
            return await ProjectExperts
                .AsNoTracking()
                .Where(x => x.OrganizationId == organizationId)
                .Select(x => x.ProjectId)
                .ToArrayAsync(cancellationToken);
        }

        public async Task<IEnumerable<ProjectId>> GetProjectIdsByCustomerPersonIdAsync(UserGuid personId, CancellationToken cancellationToken = default)
        {
            return await Projects
                .AsNoTracking()
                .Where(x => x.CustomerUserGuid == personId)
                .Select(x => x.Id)
                .ToArrayAsync(cancellationToken);
        }

        public async Task<IEnumerable<ProjectId>> GetProjectIdsByExpertPersonIdAsync(UserGuid personId, CancellationToken cancellationToken = default)
        {
            return await ProjectExperts
                .AsNoTracking()
                .Where(x => x.PersonId == personId)
                .Select(x => x.ProjectId)
                .ToArrayAsync(cancellationToken);
        }

        public async Task<IEnumerable<ProgramId>> GetProjectsProgramIdsAsync(CancellationToken cancellationToken = default)
        {
            return await Projects
                .AsNoTracking()
                .Include(x => x.ThematicGroups)
                .SelectMany(x => x.ThematicGroups)
                .Select(x => x.ProgramId)
                .ToArrayAsync(cancellationToken);
        }
    }
}
