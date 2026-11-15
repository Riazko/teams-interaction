using TeamProject.Domain.ValueObjects.Organization;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.Projects.Domain.Entities
{
    public class ProjectExpertEntity
    {
        /// <summary>
        /// Сущность была изменена с помощью доступных методов для редактирования
        /// </summary>
        internal bool IsChanged { get; private set; } = false;

        private ProjectExpertEntity() { }

        internal ProjectExpertEntity(ProjectId projectId, UserGuid personId, string personName, OrganizationId organizationId, OrganizationName organizationName, EmailAddress? email, PhoneNumber? phone)
        {
            ProjectId = projectId;
            PersonId = personId;
            PersonName = personName;
            OrganizationId = organizationId;
            OrganizationName = organizationName;
            Email = email;
            Phone = phone;
        }

        public ProjectId ProjectId { get; private set; } = null!; // Not editable

        public UserGuid PersonId { get; private set; } = null!; // Not editable

        public string PersonName { get; private set; } = null!;

        internal void SetPersonName(string personName)
        {
            if (PersonName == personName) return;

            PersonName = personName;
            IsChanged = true;
        }

        public OrganizationId OrganizationId { get; private set; } = null!;

        public void SetOrganizationId(OrganizationId organizationId)
        {
            if (OrganizationId == organizationId) return;

            OrganizationId = organizationId;
            IsChanged = true;
        }

        public OrganizationName OrganizationName { get; private set; } = null!;

        internal void SetOrganizationName(OrganizationName organizationName)
        {
            if (OrganizationName == organizationName) return;

            OrganizationName = organizationName;
            IsChanged = true;
        }

        public EmailAddress? Email { get; private set; }

        internal void SetEmailAddress(EmailAddress? email)
        {
            if (Email == email) return;

            Email = email;
            IsChanged = true;
        }

        public PhoneNumber? Phone { get; private set; }

        internal void SetPhoneNumber(PhoneNumber? phone)
        {
            if (Phone == phone) return;

            Phone = phone;
            IsChanged = true;
        }
    }
}
