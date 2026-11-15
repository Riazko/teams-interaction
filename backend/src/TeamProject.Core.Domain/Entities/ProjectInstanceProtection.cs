using TeamProject.Core.Domain.Contracts;
using TeamProject.Core.Domain.Services;
using TeamProject.Domain.Events;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Users.Contract.Models;
using TeamProject.Shared;

namespace TeamProject.Core.Domain.Entities
{
    public class ProjectInstanceProtection : Entity, IHasUserDetails
    {
        private ProjectInstanceProtection()
        {
            // EF
        }

        private ProjectInstanceProtection(InstanceId instanceId, UserGuid creatorId, DateOnly date, TimeRange timeRange, bool online, string location, string? comment)
        {
            InstanceId = instanceId;
            CreatorId = creatorId;
            CreatedAt = DateTime.UtcNow;
            Date = date;
            BeginTime = timeRange.Beginning;
            EndTime = timeRange.Ending;
            Online = online;
            Location = location;
            Comment = comment;
        }

        public static ProjectInstanceProtection Create(InstanceId instanceId, UserGuid creatorId, DateOnly date, TimeRange timeRange, bool online, string location, string? comment)
        {
            var entity = new ProjectInstanceProtection(instanceId, creatorId, date, timeRange, online, location, comment);

            entity.AddDomainEvent(new ProtectionCreated(instanceId, creatorId, date, timeRange, online, location, comment));

            return entity;
        }

        public InstanceId InstanceId { get; private set; } = null!;

        public DateTime CreatedAt { get; private set; }

        public UserGuid CreatorId { get; private set; } = null!;

        public DateOnly Date { get; private set; }

        public TimeOnly BeginTime { get; private set; }

        public TimeOnly EndTime { get; private set; }

        public bool Online { get; private set; }

        public string Location { get; private set; } = null!;

        public string? Comment { get; private set; }

        public void Update(DateOnly date, TimeRange timeRange, bool online, string location, string? comment)
        {
            Date = date;
            BeginTime = timeRange.Beginning;
            EndTime = timeRange.Ending;
            Online = online;
            Location = location;
            Comment = comment;

            AddDomainEvent(new ProtectionChanged(InstanceId, CreatorId, Date, new TimeRange(BeginTime, EndTime), Online, Location, Comment));
        }

        private IUserDetailsAccessor? userDetailsAccessor;

        public void InjectService(IUserDetailsAccessor userDetailsAccessor) => this.userDetailsAccessor = userDetailsAccessor;

        /// <summary>
        /// Получить сведения об авторе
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
