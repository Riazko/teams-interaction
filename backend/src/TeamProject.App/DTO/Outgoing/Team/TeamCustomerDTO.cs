using TeamProject.App.DTO.Outgoing.Person;

namespace TeamProject.App.DTO.Outgoing.Team
{
    public class TeamCustomerDTO(string fullname, PersonContactsDTO contacts, string? organization)
    {
        public string Fullname { get; } = fullname;

        public string? AvatarUrl { get; } = null;

        public PersonContactsDTO Contacts { get; } = contacts;

        public string? Organization { get; } = organization;
    }
}
