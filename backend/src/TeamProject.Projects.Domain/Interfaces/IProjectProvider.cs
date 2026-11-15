using TeamProject.Domain.ValueObjects.Project;

namespace TeamProject.Projects.Domain.Interfaces
{
    public interface IProjectProvider
    {
        /// <summary>
        /// Уведомить ЛКП о смене статуса команд проекта
        /// </summary>
        /// <param name="projectId">Идентификатор проекта</param>
        /// <param name="hasStudents">Признак наличия либо отсутствия студентов</param>
        public Task NotifyAboutTeamsStatusChangedAsync(ProjectId projectId, bool hasStudents, CancellationToken cancellationToken = default);

        /// <summary>
        /// Получить тело файла - приложения к проекту
        /// </summary>
        public Task<byte[]> DownloadProjectAttachmentAsync(int projectAttachmentId, CancellationToken cancellationToken = default);
    }
}
