using TeamProject.Domain.ValueObjects.EduProgram;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Projects.Contract.Models;

namespace TeamProject.Projects.Contract
{
    public interface IProjectsModuleAPI
    {
        /// <summary>
        /// Получить данные о проекте по его идентификатору
        /// </summary>
        public Task<Project> GetProjectAsync(ProjectId projectId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Получить проект по заданному идентификатору тематической группы проекта (нужно для импорта данных из ИТС)
        /// </summary>
        public Task<Project> GetByThematicGroupIdAsync(ThematicGroupId thematicGroupId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Скачать приложение к проекту
        /// </summary>
        public Task<byte[]> DownloadProjectAttachmentAsync(int projectAttachmentId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Получить идентификаторы образовательных программ всех проектов
        /// </summary>
        public Task<IEnumerable<ProgramId>> GetProjectsProgramIdsAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Обновить (создав при его отсутствии) проект данными из lk-connect
        /// </summary>
        public Task<bool> UpdateProjectAsync(string payload, CancellationToken cancellationToken = default);

        /// <summary>
        /// Удалить эксперта проекта на основе данных из lk-connect
        /// </summary>
        public Task<bool> RemoveExpertAsync(string payload, CancellationToken cancellationToken = default);

        public Task UpdateCustomerPersonsAsync(UserGuid userId, string fullname, EmailAddress? emailAddress, PhoneNumber? phoneNumber, CancellationToken cancellationToken = default);

        public Task UpdateExpertPersonsAsync(UserGuid userId, string fullname, EmailAddress? emailAddress, PhoneNumber? phoneNumber, CancellationToken cancellationToken = default);
    }
}
