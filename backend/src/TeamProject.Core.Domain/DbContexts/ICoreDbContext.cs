using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Document;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Domain.ValueObjects.Participant;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Shared;

namespace TeamProject.Core.Domain.DbContexts
{
    /// <summary>
    /// Основной контекст БД приложения
    /// </summary>
    public interface ICoreDbContext
    {
        /// <summary>
        /// Получить идентификаторы всех имеющихся экземпляров проекта
        /// </summary>
        public Task<IEnumerable<InstanceId>> GetAllProjectInstanceIds(CancellationToken cancellationToken = default);

        /// <summary>
        /// Получить экземпляры проекта по идентификатору проекта
        /// </summary>
        public Task<IEnumerable<ProjectInstance>> GetProjectInstancesByProjectIdAsync(ProjectId projectId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Получить экземпляр проекта по его идентификатору
        /// </summary>
        public Task<ProjectInstance?> GetProjectInstanceByIdAsync(InstanceId id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Получить экземпляр проекта по идентификатору итерации
        /// </summary>
        public Task<ProjectInstance?> GetProjectInstanceByIterationIdAsync(IterationId iterationId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Получить экземпляр проекта по идентификатору документа
        /// </summary>
        public Task<ProjectInstance?> GetProjectInstanceByDocumentIdAsync(DocumentId documentId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Получить экземпляр проекта по идентификатору участника
        /// </summary>
        public Task<ProjectInstance?> GetProjectInstanceByParticipantIdAsync(ParticipantId participantId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Получить файл по идентификатору документа
        /// </summary>
        public Task<UploadedFile?> GetFileDocumentByIdAsync(DocumentId documentId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Есть ли оценки в итерации
        /// </summary>
        public Task<bool> HasGradesInTheIteration(IterationId iterationId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Сохранить изменения
        /// </summary>
        public Task SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
