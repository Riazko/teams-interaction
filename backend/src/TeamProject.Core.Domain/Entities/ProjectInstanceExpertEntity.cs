using TeamProject.Core.Domain.Contracts;
using TeamProject.Core.Domain.Services;
using TeamProject.Domain.ValueObjects.Organization;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Users.Contract.Models;

namespace TeamProject.Core.Domain.Entities
{
    public class ProjectInstanceExpertEntity : IHasUserDetails
    {
        private ProjectInstanceExpertEntity()
        {
            // EF
        }

        internal ProjectInstanceExpertEntity(InstanceId instanceId, UserGuid userGuid, OrganizationId organizationId, string organizationName)
        {
            InstanceId = instanceId;
            PersonId = userGuid.Value;
            OrganizationName = organizationName;
            OrganizationId = organizationId;
        }

        public InstanceId InstanceId { get; private set; } = null!;

        public Guid PersonId { get; private set; }

        public OrganizationId OrganizationId { get; private set; } = null!;

        public string OrganizationName { get; private set; } = null!;

        public void SetOrganization(OrganizationId orgId, string orgName)
        {
            OrganizationId = orgId;
            OrganizationName = orgName;
        }

        private IUserDetailsAccessor? userDetailsAccessor;

        public void InjectService(IUserDetailsAccessor userDetailsAccessor) => this.userDetailsAccessor = userDetailsAccessor;

        /// <summary>
        /// Получить сведения о персоне
        /// </summary>
        public async Task<PersonDetails> GetPersonAsync(CancellationToken cancellationToken = default)
        {
            if (userDetailsAccessor is null)
            {
                throw new InvalidOperationException("Модуль \"Пользователи\" не инициализирован");
            }

            return await userDetailsAccessor.GetAsync(new UserGuid(PersonId), cancellationToken);
        }
    }
}
