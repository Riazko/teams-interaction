using TeamProject.App.DTO.Outgoing.Person;

namespace TeamProject.App.DTO.Outgoing.Team
{
    public class TeamExpertDTO(string fullname)
    {
        public string Fullname { get; } = fullname;

        public string? AvatarUrl { get; } = null;

        public PersonContactsDTO Contacts { get; set; } = null!;

        public string? Organization { get; set; } = null;

        public bool InvitedByTheTeam { get; set; }
    }
}
