using TeamProject.App.DTO.Outgoing.Person;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.App.DTO.Outgoing.Team
{
    public class TeamCuratorDTO(UserGuid userId, string fullname, string? avatarUrl, PersonContactsDTO contacts)
    {
        public UserGuid UserId { get; } = userId;

        public string Fullname { get; } = fullname;

        public string? AvatarUrl { get; } = avatarUrl;

        public PersonContactsDTO Contacts { get; } = contacts;

        public int? GitlabAccessLevelId { get; set; }
    }
}
