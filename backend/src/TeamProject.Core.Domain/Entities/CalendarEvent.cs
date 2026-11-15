using TeamProject.Core.Domain.Contracts;
using TeamProject.Core.Domain.Services;
using TeamProject.Domain.Events;
using TeamProject.Domain.ValueObjects.Meeting;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Users.Contract.Models;
using TeamProject.Shared;

namespace TeamProject.Core.Domain.Entities
{
    public class CalendarEvent : Entity, IHasUserDetails
    {
        /// <summary>
        /// Максимальное количество символов в поле "Название"
        /// </summary>
        public const int TITLE_MAX_LENGTH = 64;

        /// <summary>
        /// Максимальное количество символов в поле "Описание"
        /// </summary>
        public const int DESCRIPTION_MAX_LENGTH = 256;

        private CalendarEvent()
        {
            // EF constructor
        }

        public static CalendarEvent Create(InstanceId instanceId, UserGuid creatorId, string title, DateOnly date, TimeRange timeRange, IEnumerable<UserGuid> participantIds, string? description, string? location)
        {
            var entity = new CalendarEvent
            {
                Id = MeetingId.Create(),
                CreatorId = creatorId,
                InstanceId = instanceId,
                Title = title,
                BeginDate = date,
                EndDate = date,
                BeginTime = timeRange.Beginning,
                EndTime = timeRange.Ending,
                Description = description,
                Location = location,
                ParticipantIds = [.. participantIds.Distinct()],
            };

            var entityCreatedEvent = new MeetingCreated(creatorId, entity.Id, entity.InstanceId, entity.Title, entity.BeginDate, entity.TimeRange, entity.ParticipantIds)
            {
                Description = entity.Description,
                Location = entity.Location,
            };

            entity.AddDomainEvent(entityCreatedEvent);
            return entity;
        }

        public MeetingId Id { get; private set; } = null!;

        public InstanceId InstanceId { get; private set; } = null!;

        public UserGuid CreatorId { get; private set; } = null!;

        public string Title { get; private set; } = null!;

        public string? Description { get; private set; }

        public DateOnly BeginDate { get; private set; }

        public DateOnly Date => BeginDate;

        public TimeOnly? BeginTime { get; private set; }

        public DateOnly? EndDate { get; private set; }

        public TimeOnly? EndTime { get; private set; }

        public TimeRange TimeRange
        {
            get
            {
                var beginTime = BeginTime ?? TimeOnly.MinValue;

                TimeOnly endTime;

                if (EndDate.HasValue && BeginDate < EndDate.Value)
                {
                    // Обработка легаси данных: если дата окончания позже даты начала, в качестве времени окончания используем 23:59:59
                    endTime = TimeOnly.MaxValue;
                }
                else
                {
                    endTime = EndTime ?? TimeOnly.MaxValue;
                }
                return new TimeRange(beginTime, endTime);
            }
        }

        public string? Location { get; private set; }

        public UserGuid[] ParticipantIds { get; private set; } = null!;

        public void SetTitle(string title)
        {
            Title = title;
        }

        public void SetDescription(string? description)
        {
            Description = description;
        }

        public void SetLocation(string? location)
        {
            Location = location;
        }

        public void SetParticipantIds(IEnumerable<UserGuid> userIds)
        {
            ParticipantIds = [.. userIds.Distinct()];
        }

        public void ChangeDateTimeRange(DateOnly date, TimeRange timeRange)
        {
            BeginDate = date;
            EndDate = date;
            BeginTime = timeRange.Beginning;
            EndTime = timeRange.Ending;
        }

        private IUserDetailsAccessor? userDetailsAccessor;

        public void InjectService(IUserDetailsAccessor userDetailsAccessor) => this.userDetailsAccessor = userDetailsAccessor;

        /// <summary>
        /// Получить сведения о создателе встречи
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
        /// Получить сведения о участниках
        /// </summary>
        public async Task<IEnumerable<PersonDetails>> GetParticipantsAsync(CancellationToken cancellationToken = default)
        {
            if (userDetailsAccessor is null)
            {
                throw new InvalidOperationException("Модуль \"Пользователи\" не инициализирован");
            }

            List<PersonDetails> persons = [];

            foreach (var participantId in ParticipantIds)
            {
                persons.Add(await userDetailsAccessor.GetAsync(participantId, cancellationToken));
            }

            return persons;
        }
    }
}
