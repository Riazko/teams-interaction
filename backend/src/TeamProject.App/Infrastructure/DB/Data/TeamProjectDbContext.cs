using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Reflection;
using TeamProject.App.Infrastructure.DB.Constants;
using TeamProject.App.Infrastructure.DB.Interceptors;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Document;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Domain.ValueObjects.Participant;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Infrastructure.FileStorage;
using TeamProject.Platform.Settings;
using TeamProject.Shared;

namespace TeamProject.App.Infrastructure.DB.Data
{
    public class TeamProjectDbContext(
        IPostgresSettings postgresSettings,
        IFilesystemStorageSettings filesystemStorageSettings,
        InjectServicesInterceptor userModuleInjectionInterceptor,
        DbContextOptions<TeamProjectDbContext> options,
        IDomainEventDispatcher domainEventDispatcher) : DbContext(options), ICoreDbContext
    {
        private readonly string rootPath = filesystemStorageSettings.RootPath;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql(postgresSettings.ConnectionString);

            if (postgresSettings.LogSqlQueries)
            {
                optionsBuilder.LogTo(x => Console.WriteLine($"{x}\n"), LogLevel.Information);
            }

            optionsBuilder.AddInterceptors(userModuleInjectionInterceptor);
        }

        public DbSet<UserAction> UserActions { get; set; }

        public DbSet<EduProgram> Programs { get; set; }

        public DbSet<ProjectEntity> Projects { get; set; }
        public DbSet<ProjectInstance> ProjectInstances { get; set; }

        public DbSet<ProjectInstanceExternalFeedback> ProjectInstanceExternalFeedbacks { get; set; }

        public DbSet<ProjectInstanceProtection> ProjectInstanceProtections { get; set; }
        public DbSet<ProjectInstanceProtectionInvite> ProjectInstanceProtectionInvites { get; set; }
        public DbSet<ProjectInstanceProtectionFeedback> ProjectInstanceProtectionFeedbacks { get; set; }
        public DbSet<ProjectInstanceFeedbackForStudent> ProjectInstanceFeedbacksForStudents { get; set; }
        public DbSet<ProjectInstanceExpertEntity> ProjectInstanceExperts { get; set; }
        public DbSet<ProjectInstanceExpertInviteEntity> ProjectInstanceExpertInvites { get; set; }
        public DbSet<ProjectInstanceProtocolEntity> ProjectInstanceProtocols { get; set; }
        public DbSet<ProjectInstancePublicationEntity> ProjectInstancePublications { get; set; }

        public DbSet<Subgroup> Subgroups { get; set; }

        public DbSet<SubgroupProtocolEntity> SubgroupProtocols { get; set; }

        public DbSet<Participant> Participants { get; set; }

        public DbSet<Iteration> Iterations { get; set; }

        public DbSet<IterationFeedbackEntity> IterationFeedbacks { get; set; }

        public DbSet<CalendarEvent> Events { get; set; }

        public DbSet<TaskEntity> Tasks { get; set; }

        public DbSet<TaskAttachmentEntity> TaskAttachments { get; set; }

        public DbSet<TaskCommentEntity> TaskComments { get; set; }

        public DbSet<TaskStateChangeEntity> TaskStateChanges { get; set; }

        public DbSet<Document> Documents { get; set; }

        public DbSet<DiscussionMessage> DiscussionMessages { get; set; }

        public DbSet<EstimationFromStudentToStudent> EstimationsFromStudentToStudent { get; set; }
        public DbSet<EstimationFromCuratorToStudent> EstimationsFromCuratorToStudent { get; set; }
        public DbSet<EstimationFromStudentToCurator> EstimationsFromStudentToCurator { get; set; }

        public DbSet<InstanceStudentResult> InstanceStudentResults { get; set; }

        public DbSet<Notification> Notifications { get; set; }

        //public DbSet<ProjectInstanceResultEntity> ProjectInstanceResults { get; set; }
        public DbSet<ProjectInstanceResultExpertEntity> ProjectInstanceResultExperts { get; set; }

        public DbSet<FeedbackFromStudent> FeedbacksFromStudents { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            ChangeTracker.DetectChanges();

            await ProcessFilesCreationAsync(cancellationToken);

            // Запрет создания/изменения/удаления некоторых сущностей

            ProcessNotEditableEntities(ChangeTracker.Entries<ProjectEntity>()); // Сущности "Проект"
            ProcessNotEditableEntities(ChangeTracker.Entries<ThematicGroup>()); // Сущности "Тематическая группа проекта"
            // ProcessNotEditableEntities(ChangeTracker.Entries<EduProgram>()); // Сущности "Образовательная программа"

            // Сущности "Экземпляр проекта" запрещено удалять
            foreach (var item in ChangeTracker.Entries<ProjectInstance>().Where(e => e.State == EntityState.Deleted))
            {
                item.State = EntityState.Unchanged;
            }

            ProcessSoftDeletion(ChangeTracker.Entries<Iteration>());
            ProcessSoftDeletion(ChangeTracker.Entries<Document>());
            ProcessSoftDeletion(ChangeTracker.Entries<Subgroup>());
            ProcessSoftDeletion(ChangeTracker.Entries<Participant>());

            var result = await base.SaveChangesAsync(cancellationToken);

            await ProcessDomainEventsAsync(cancellationToken);

            ProcessFilesDeletion();

            return result;
        }

        /// <summary>
        /// Создать новые файлы из "файлосодержащих" сущностей
        /// </summary>
        private async Task ProcessFilesCreationAsync(CancellationToken cancellationToken)
        {
            foreach (var entity in ChangeTracker.Entries<FileContainingEntity>().Select(e => e.Entity))
            {
                foreach (var uploadedFile in entity.GetFilesForCreation())
                {
                    var filepath = Path.Combine(rootPath, uploadedFile.Key);

                    if (File.Exists(filepath))
                    {
                        throw new Exception("File already exists");
                    }

                    await File.WriteAllBytesAsync(filepath, uploadedFile.Value, cancellationToken);
                }
                entity.ClearFilesForCreation();
            }
        }

        /// <summary>
        /// Удалить удаляемые файлы из "файлосодержащих" сущностей
        /// </summary>
        private void ProcessFilesDeletion()
        {
            foreach (var entity in ChangeTracker.Entries<FileContainingEntity>().Select(e => e.Entity))
            {
                foreach (var fileForDeletion in entity.GetFilesForDeletion())
                {
                    var filepath = Path.Combine(rootPath, fileForDeletion);

                    if (File.Exists(filepath))
                    {
                        File.Delete(filepath);
                    }
                }
                entity.ClearFilesForDeletion();
            }
        }

        /// <summary>
        /// Реализация "Мягкого удаления" сущностей
        /// </summary>
        private static void ProcessSoftDeletion<T>(IEnumerable<EntityEntry<T>> entries) where T : class
        {
            foreach (var entry in entries.Where(x => x.State == EntityState.Deleted))
            {
                entry.State = EntityState.Unchanged;

                var isDeleted = entry.Property<bool>(HiddenEntityField.IS_DELETED);

                isDeleted.CurrentValue = true;
                isDeleted.IsModified = true;
            }
        }

        /// <summary>
        /// Реализация запрета на создание/изменение/удаление сущностей
        /// </summary>
        private static void ProcessNotEditableEntities<T>(IEnumerable<EntityEntry<T>> entries) where T : class
        {
            foreach (var entry in entries)
            {
                entry.State = GetNotEditableEntityState(entry.State);
            }
        }

        private static EntityState GetNotEditableEntityState(EntityState originalState)
        {
            return originalState switch
            {
                EntityState.Added => EntityState.Detached,
                EntityState.Modified => EntityState.Unchanged,
                EntityState.Deleted => EntityState.Unchanged,
                _ => originalState,
            };
        }

        public async Task<bool> HasGradesInTheIteration(IterationId iterationId, CancellationToken cancellationToken = default)
        {
            if (await EstimationsFromCuratorToStudent.Where(x => x.IterationId == iterationId).AnyAsync(cancellationToken))
            {
                return true;
            }

            if (await EstimationsFromStudentToCurator.Where(x => x.IterationId == iterationId).AnyAsync(cancellationToken))
            {
                return true;
            }
            
            if (await EstimationsFromStudentToStudent.Where(x => x.IterationId == iterationId).AnyAsync(cancellationToken))
            {
                return true;
            }

            return false;
        }


        public override int SaveChanges()
        {
            throw new NotImplementedException();
        }

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            throw new NotImplementedException();
        }

        private async Task ProcessDomainEventsAsync(CancellationToken cancellationToken)
        {
            var entities = ChangeTracker
                .Entries<Entity>()
                .Select(entry => entry.Entity);

            await domainEventDispatcher.DispatchAndClearEvents(entities, cancellationToken);
        }

        public IQueryable<ProjectInstance> PrepareInstancesQuery(bool asReadOnly = false)
        {
            IQueryable<ProjectInstance> query = ProjectInstances;

            if (asReadOnly)
            {
                query = query.AsNoTracking();
            }

            query = query
                .Include(x => x.Project)
                .ThenInclude(x => x.ThematicGroups)
                .ThenInclude(x => x.Program)
                .Include(x => x.Publication)
                .Include(x => x.Protocol)
                .Include(x => x.PermissionToPublish)
                .Include(x => x.Experts)
                .Include(x => x.InvitedExperts)
                .Include(x => x.Iterations)
                .Include(x => x.Documents)
                //.Include("students")
                .Include(x => x.Subgroups)
                .Include(x => x.Students)
                .AsSplitQuery();

            return query;
        }

        public async Task<IEnumerable<InstanceId>> GetAllProjectInstanceIds(CancellationToken cancellationToken = default)
        {
            var ids = await ProjectInstances
                .AsNoTracking()
                .Select(x => x.Id)
                .ToArrayAsync(cancellationToken);

            return ids;
        }

        public async Task<IEnumerable<ProjectInstance>> GetProjectInstancesByProjectIdAsync(ProjectId projectId, CancellationToken cancellationToken = default)
        {
            var entities = await PrepareInstancesQuery()
                .Where(x => x.ProjectId == projectId)
                .ToArrayAsync(cancellationToken);

            return entities;
        }

        public async Task<ProjectInstance?> GetProjectInstanceByIdAsync(InstanceId id, CancellationToken cancellationToken = default)
        {
            var entity = await PrepareInstancesQuery()
                .Where(x => x.Id == id)
                .SingleOrDefaultAsync(cancellationToken);

            return entity;
        }

        public async Task<ProjectInstance?> GetProjectInstanceByIterationIdAsync(IterationId iterationId, CancellationToken cancellationToken = default)
        {
            var entity = await PrepareInstancesQuery()
                .Where(x => x.Iterations.Any(iter => iter.Id == iterationId))
                .SingleOrDefaultAsync(cancellationToken);

            return entity;
        }

        public async Task<ProjectInstance?> GetProjectInstanceByDocumentIdAsync(DocumentId documentId, CancellationToken cancellationToken = default)
        {
            var entity = await PrepareInstancesQuery()
                .Where(x => x.Documents.Any(doc => doc.Id == documentId))
                .SingleOrDefaultAsync(cancellationToken);

            return entity;
        }

        public async Task<ProjectInstance?> GetProjectInstanceByParticipantIdAsync(ParticipantId participantId, CancellationToken cancellationToken = default)
        {
            var entity = await PrepareInstancesQuery()
                .Where(x => x.Students.Any(x => x.Id == participantId))
                .SingleOrDefaultAsync(cancellationToken);

            return entity;
        }

        public async Task<UploadedFile?> GetFileDocumentByIdAsync(DocumentId documentId, CancellationToken cancellationToken = default)
        {
            var document = await Documents
                .AsNoTracking()
                .Where(x => x.Id == documentId)
                .SingleOrDefaultAsync(cancellationToken);

            if (document is null)
            {
                return null;
            }

            if (string.IsNullOrEmpty(document.Filename))
            {
                return null;
            }

            var filepath = document.GetFilePath(rootPath);

            if (!File.Exists(filepath))
            {
                if (document.OldId.HasValue) // TODO: Это поддержка старых идентификаторов до перехода на гуиды. Надо бы файлы тоже переименовать и убрать этот костыль.
                {
                    filepath = document.GetLegacyFilePath(rootPath);

                    if (!File.Exists(filepath))
                    {
                        return null;
                    }
                }
                else
                {
                    return null;
                }
            }

            return new(document.Filename, await File.ReadAllBytesAsync(filepath, cancellationToken));
        }

        Task ICoreDbContext.SaveChangesAsync(CancellationToken cancellationToken)
        {
            return SaveChangesAsync(cancellationToken);
        }
    }
}
