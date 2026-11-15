using TeamProject.Core.Domain.Contracts;
using TeamProject.Core.Domain.Services;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Users.Contract.Models;

namespace TeamProject.Core.Domain.Entities
{
    public class ProjectInstanceProtectionInvite : IHasUserDetails
    {
        private ProjectInstanceProtectionInvite()
        {
            // EF
        }

        public ProjectInstanceProtectionInvite(InstanceId instanceId, UserGuid invitedUserId, UserRoleInProject invitedUserRoleId)
        {
            InstanceId = instanceId;
            InvitedUserId = invitedUserId;
            InvitedUserRoleId = invitedUserRoleId;

            CreatedAt = DateTime.UtcNow;
        }

        public InstanceId InstanceId { get; private set; } = null!;

        public UserGuid InvitedUserId { get; private set; } = null!;

        public UserRoleInProject InvitedUserRoleId { get; private set; }

        public DateTime CreatedAt { get; private set; }

        public DateTime? SentAt { get; set; }

        public DateTime? AcceptedAt { get; private set; }

        public void Accept()
        {
            AcceptedAt ??= DateTime.UtcNow;
        }

        private IUserDetailsAccessor? userDetailsAccessor;

        public void InjectService(IUserDetailsAccessor userDetailsAccessor) => this.userDetailsAccessor = userDetailsAccessor;

        /// <summary>
        /// Получить сведения о приглашенном
        /// </summary>
        public async Task<PersonDetails> GetInvitedPersonAsync(CancellationToken cancellationToken = default)
        {
            if (userDetailsAccessor is null)
            {
                throw new InvalidOperationException("Модуль \"Пользователи\" не инициализирован");
            }

            return await userDetailsAccessor.GetAsync(InvitedUserId, cancellationToken);
        }
    }
}
