using TeamProject.Core.Domain.Contracts;
using TeamProject.Core.Domain.Services;
using TeamProject.Domain.ValueObjects.Task;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Users.Contract.Models;

namespace TeamProject.Core.Domain.Entities
{
    /// <summary>
    /// Приложенный к задаче файл
    /// </summary>
    public class TaskAttachmentEntity : IHasUserDetails
    {
        private TaskAttachmentEntity()
        {
            // EF
        }

        public TaskAttachmentEntity(TaskId taskId, UserGuid creatorId, string filename)
        {
            TaskId = taskId;

            CreatorId = creatorId;
            CreatedAt = DateTime.UtcNow;
            
            Filename = filename;
        }

        public int Id { get; private set; }

        public TaskId TaskId { get; private set; } = null!;

        public DateTime CreatedAt { get; private set; }

        public UserGuid CreatorId { get; private set; } = null!;

        public string Filename { get; private set; } = null!;

        private IUserDetailsAccessor? userDetailsAccessor;

        public void InjectService(IUserDetailsAccessor userDetailsAccessor) => this.userDetailsAccessor = userDetailsAccessor;

        /// <summary>
        /// Получить сведения о создателе
        /// </summary>
        public async Task<PersonDetails> GetCreatorAsync(CancellationToken cancellationToken = default)
        {
            if (userDetailsAccessor is null)
            {
                throw new InvalidOperationException("Модуль \"Пользователи\" не инициализирован");
            }

            return await userDetailsAccessor.GetAsync(CreatorId, cancellationToken);
        }
    }
}
