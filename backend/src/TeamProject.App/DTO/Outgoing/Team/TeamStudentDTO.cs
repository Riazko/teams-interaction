using TeamProject.App.DTO.Outgoing.Person;
using TeamProject.Domain.ValueObjects.Participant;
using TeamProject.Domain.ValueObjects.Student;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.App.DTO.Outgoing.Team
{
    public class TeamStudentDTO(ParticipantId id, UserGuid userId, StudentId studentId, string fullname, string? avatarUrl, PersonContactsDTO contacts)
    {
        public ParticipantId Id { get; } = id;

        public UserGuid UserId { get; } = userId;

        public StudentId StudentId { get; } = studentId;

        public string Fullname { get; } = fullname;

        public string? AvatarUrl { get; } = avatarUrl;

        public PersonContactsDTO Contacts { get; } = contacts;

        public string? GroupName { get; set; }

        public string? Role { get; set; }

        public string? CompetencyBasedRole { get; set; }

        public int? GitlabAccessLevelId { get; set; }
    }
}
