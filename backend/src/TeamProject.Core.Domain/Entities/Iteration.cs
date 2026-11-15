using TeamProject.Core.Domain.Contracts;
using TeamProject.Core.Domain.Services;
using TeamProject.Domain.ValueObjects.Document;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Users.Contract.Models;

namespace TeamProject.Core.Domain.Entities
{
    /// <summary>
    /// Итерация проекта
    /// </summary>
    public class Iteration : IHasUserDetails
    {
        /// <summary>
        /// За сколько дней до окончания итерации можно начинать оценивать участников
        /// </summary>
        public const int DAYS_FOR_ESTIMATION_BEFORE_ITERATION_END = 3;

        /// <summary>
        /// Сколько дней после завершения последней итерации разрешено выставлять оценки участникам
        /// </summary>
        public const int DAYS_FOR_ESTIMATION_AFTER_LAST_ITERATION_END = 3;

        /// <summary>
        /// Количество дней после завершения последней итерации, в течение которых администраторы могут изменять оценки участников
        /// </summary>
        public const int DAYS_FOR_OVERRIDE_SCORES_BY_ADMIN = 10;

        /// <summary>
        /// Количество дней до завершения периода оценивания, когда будет отправлено уведомление
        /// </summary>
        public const int DAYS_BEFORE_ITERATION_GRADING_END_FOR_NOTIFICATION = 2;

        private Iteration()
        {
            // EF
        }

        internal Iteration(UserGuid creatorId, InstanceId instanceId, string title, string? description, DateRange livePeriod, DateRange gradingPeriod)
        {
            InstanceId = instanceId;

            Title = title;
            Description = description;

            Beginning = livePeriod.Beginning;
            Ending = livePeriod.Ending;

            GradingPeriodBeginning = gradingPeriod.Beginning;
            GradingPeriodEnding = gradingPeriod.Ending;

            CreatorId = creatorId;
            CreatedAt = DateTime.UtcNow;
        }

        public IterationId Id { get; private set; } = null!;

        public InstanceId InstanceId { get; private set; } = null!;

        public DateTime CreatedAt { get; private set; }

        public UserGuid CreatorId { get; private set; } = null!;

        public string Title { get; set; } = null!;

        public string? Description { get; set; }

        public DateOnly Beginning { get; private set; }

        public DateOnly Ending { get; private set; }

        public DateRange LivePeriod => new(Beginning, Ending);

        public DateOnly GradingPeriodBeginning { get; private set; }

        public DateOnly GradingPeriodEnding { get; private set; }

        /// <summary>
        /// Задать период оценивания итерации
        /// </summary>
        public void SetGradingPeriod(DateRange gradingPeriod)
        {
            GradingPeriodBeginning = gradingPeriod.Beginning;
            GradingPeriodEnding = gradingPeriod.Ending;
        }

        /// <summary>
        /// Период для оценивания итерации
        /// </summary>
        public DateRange GradingPeriod => new(GradingPeriodBeginning, GradingPeriodEnding);

        /// <summary>
        /// Дата и время последней публикации итогов итерации (документов)
        /// TODO: Вынести в отдельную сущность, где будут храниться исключительно данные о публикации итогов итерации
        /// Все поля станут обязательными. Первичным ключом станет идентификатор итерации
        /// </summary>
        public DateTime? PublishedAt { get; private set; }

        public UserGuid? PublisherId { get; private set; }

        /// <summary>
        /// TODO: Вынести в отдельную сущность
        /// </summary>
        public string? PublishedComment { get; private set; }

        /// <summary>
        /// TODO: Вынести в отдельную сущность
        /// </summary>
        public string? PublishedByRole { get; private set; }

        /// <summary>
        /// Опубликовать результаты итерации (т.е. отметить итерацию как "опубликованную")
        /// </summary>
        public void Publish(UserGuid publisherId, string? publisherRole, string? comment)
        {
            PublishedAt = DateTime.UtcNow;
            PublisherId = publisherId;
            PublishedByRole = publisherRole;
            PublishedComment = comment;
        }

        /// <summary>
        /// Отменить публикацию результатов итерации
        /// </summary>
        public void UnPublish()
        {
            PublishedAt = null;
            PublisherId = null;
            PublishedByRole = null;
            PublishedComment = null;
        }

        /// <summary>
        /// Задать новый срок итерации
        /// </summary>
        public Iteration SetDates(DateRange dates)
        {
            Beginning = dates.Beginning;
            Ending = dates.Ending;

            return this;
        }

        /// <summary>
        /// Идентификатор папки с итогами итерации
        /// </summary>
        public DocumentId? ResultsFolderId { get; private set; }

        /// <summary>
        /// Идентификатор папки с приложениями к итерации
        /// </summary>
        public DocumentId? AttachmentsFolderId { get; private set; }

        /// <summary>
        /// Назначить папки для хранения документов итерации
        /// </summary>
        /// <param name="resultsFolderId">Папка с итогами</param>
        /// <param name="attachmentsFolderId">Папка с приложениями</param>
        public void SetFolderIds(DocumentId resultsFolderId, DocumentId attachmentsFolderId)
        {
            ResultsFolderId = resultsFolderId;
            AttachmentsFolderId = attachmentsFolderId;
        }

        /// <summary>
        /// Дата начала итерации еще не наступила
        /// </summary>
        public bool IsNotStarted => Beginning < DateOnly.FromDateTime(DateTime.Now);

        /// <summary>
        /// Дата завершения итерации еще не прошла
        /// </summary>
        public bool IsNotFinished => DateOnly.FromDateTime(DateTime.Now) <= Ending;

        /// <summary>
        /// Дата завершения итерации уже прошла
        /// </summary>
        public bool IsFinished => Ending < DateOnly.FromDateTime(DateTime.Now);

        private IUserDetailsAccessor? userDetailsAccessor;

        public void InjectService(IUserDetailsAccessor userDetailsAccessor) => this.userDetailsAccessor = userDetailsAccessor;

        /// <summary>
        /// Получить сведения о создателе итерации
        /// </summary>
        public async Task<PersonDetails> GetCreatorAsync(CancellationToken cancellationToken = default)
        {
            if (userDetailsAccessor is null)
            {
                throw new InvalidOperationException("Модуль \"Пользователи\" не инициализирован");
            }

            return await userDetailsAccessor.GetAsync(CreatorId, cancellationToken);
        }

        /// <summary>
        /// Получить сведения об опубликовавшем результаты
        /// </summary>
        public async Task<PersonDetails> GetPublisherAsync(CancellationToken cancellationToken = default)
        {
            if (userDetailsAccessor is null)
            {
                throw new InvalidOperationException("Модуль \"Пользователи\" не инициализирован");
            }

            if (PublisherId is not null)
            {
                return await userDetailsAccessor.GetAsync(PublisherId, cancellationToken);
            }
            else
            {
                throw new InvalidOperationException("Идентификатор пользователя не указан");
            }
        }
    }
}
