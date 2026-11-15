using TeamProject.Core.Domain.Contracts;
using TeamProject.Core.Domain.Services;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Domain.ValueObjects.Participant;
using TeamProject.Domain.ValueObjects.Task;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Users.Contract.Models;
using TeamProject.Shared;

namespace TeamProject.Core.Domain.Entities
{
    public class TaskEntity : Entity, IHasUserDetails
    {
        /// <summary>
        /// Количество дней до срока выполнения задачи, когда будет отправлено уведомление
        /// </summary>
        public const int DAYS_BEFORE_TASK_DEADLINE_NOTIFICATION = 1;

        private TaskEntity()
        {
            // EF
        }

        public TaskEntity(UserGuid creatorId, IterationId iterationId, string title, string? description, ParticipantId executor, DateOnly deadline, TaskState? taskState)
        {
            CreatorId = creatorId;
            CreatedAt = DateTime.UtcNow;
            IterationId = iterationId;
            Title = title;
            Description = description;
            ExecutorParticipantId = executor;
            Deadline = deadline;
            Status = taskState;
        }

        public TaskId Id { get; private set; } = null!;

        public IterationId IterationId { get; private set; } = null!;

        public DateTime CreatedAt { get; set; }

        public UserGuid CreatorId { get; set; } = null!;

        public string Title { get; set; } = null!;

        public string? Description { get; set; }

        /// <summary>
        /// Исполнитель задачи
        /// </summary>
        /// <remarks>NULL - выставляется при удалении студента из команды проекта. Пользователям это запрещено.</remarks>
        public ParticipantId? ExecutorParticipantId { get; set; } = null!;

        public DateOnly? Deadline { get; set; }

        public TaskState? Status { get; private set; }

        public int Position { get; private set; }

        public bool Key { get; set; }

        public void SetExecutor(ParticipantId participantId)
        {
            ExecutorParticipantId = participantId;
        }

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
