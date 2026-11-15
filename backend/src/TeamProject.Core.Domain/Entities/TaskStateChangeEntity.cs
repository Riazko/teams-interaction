using TeamProject.Core.Domain.Contracts;
using TeamProject.Core.Domain.Services;
using TeamProject.Domain.ValueObjects.Task;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Users.Contract.Models;

namespace TeamProject.Core.Domain.Entities
{
    /// <summary>
    /// Событие смены состояния задачи
    /// </summary>
    public class TaskStateChangeEntity : IHasUserDetails
    {
        private TaskStateChangeEntity()
        {
            // EF
        }

        public TaskStateChangeEntity(TaskId taskId, UserGuid creatorId, TaskState? fromState, TaskState? toState)
        {
            TaskId = taskId;

            CreatorId = creatorId;
            CreatedAt = DateTime.UtcNow;

            Source = fromState;
            Target = toState;
        }

        public int Id { get; private set; }

        public TaskId TaskId { get; private set; } = null!;

        public DateTime CreatedAt { get; private set; }

        public UserGuid CreatorId { get; private set; } = null!;

        public TaskState? Source { get; private set; }

        public TaskState? Target { get; private set; }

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
