using TeamProject.Core.Domain.Contracts;
using TeamProject.Core.Domain.Services;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Users.Contract.Models;

namespace TeamProject.Core.Domain.Entities
{
    public class ProjectInstanceProtectionFeedback : IHasUserDetails
    {
        private ProjectInstanceProtectionFeedback()
        {
            // EF
        }

        public ProjectInstanceProtectionFeedback(InstanceId instanceId, UserGuid creatorId, UserRoleInProject role, int score)
        {
            InstanceId = instanceId;

            CreatorId = creatorId;
            CreatedAt = DateTime.UtcNow;

            RoleId = role;
            Score = score;

            IsPartner = false;
        }

        public InstanceId InstanceId { get; private set; } = null!;

        public UserGuid CreatorId { get; private set; } = null!;

        public UserRoleInProject RoleId { get; private set; }

        public DateTime CreatedAt { get; private set; }

        public int Score { get; set; }

        public int? Stars { get; set; }

        public string? Feedback { get; set; }

        public bool AllowToPublish { get; set; }

        public bool IsPartner { get; set; }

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
