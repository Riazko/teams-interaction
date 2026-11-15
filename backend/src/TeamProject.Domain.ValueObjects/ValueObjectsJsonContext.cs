using TeamProject.Domain.ValueObjects.Document;
using TeamProject.Domain.ValueObjects.EduProgram;
using TeamProject.Domain.ValueObjects.GitLab;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Domain.ValueObjects.Meeting;
using TeamProject.Domain.ValueObjects.Notification;
using TeamProject.Domain.ValueObjects.Organization;
using TeamProject.Domain.ValueObjects.Participant;
using TeamProject.Domain.ValueObjects.Period;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.Student;
using TeamProject.Domain.ValueObjects.Subgroup;
using TeamProject.Domain.ValueObjects.Task;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.Domain.ValueObjects
{
    [JsonSourceGenerationOptions(
        PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonSerializable(typeof(DocumentId))]
    [JsonSerializable(typeof(ProgramId))]
    [JsonSerializable(typeof(ProgramCode))]
    [JsonSerializable(typeof(ProgramUuid))]
    [JsonSerializable(typeof(GitLabUserId))]
    [JsonSerializable(typeof(GitLabGroupId))]
    [JsonSerializable(typeof(IterationId))]
    [JsonSerializable(typeof(MeetingId))]
    [JsonSerializable(typeof(NotificationType))]
    [JsonSerializable(typeof(OrganizationId))]
    [JsonSerializable(typeof(OrganizationName))]
    [JsonSerializable(typeof(ParticipantId))]
    [JsonSerializable(typeof(EduYear))]
    [JsonSerializable(typeof(EduTerm))]
    [JsonSerializable(typeof(EduPeriod))]
    [JsonSerializable(typeof(ProjectId))]
    [JsonSerializable(typeof(ProjectKind))]
    [JsonSerializable(typeof(ProjectLevel))]
    [JsonSerializable(typeof(ProjectPassportNumber))]
    [JsonSerializable(typeof(ProjectCategory))]
    [JsonSerializable(typeof(ThematicGroupId))]
    [JsonSerializable(typeof(InstanceId))]
    [JsonSerializable(typeof(InstanceNumber))]
    [JsonSerializable(typeof(DateRange))]
    [JsonSerializable(typeof(TimeRange))]
    [JsonSerializable(typeof(DateTimeRange))]
    [JsonSerializable(typeof(EmailAddress))]
    [JsonSerializable(typeof(PhoneNumber))]
    [JsonSerializable(typeof(StudentId))]
    [JsonSerializable(typeof(StudentGroupId))]
    [JsonSerializable(typeof(SubgroupId))]
    [JsonSerializable(typeof(TaskId))]
    [JsonSerializable(typeof(TaskState))]
    [JsonSerializable(typeof(UserGuid))]
    [JsonSerializable(typeof(AccountName))]
    [JsonSerializable(typeof(TeacherKey))]
    public partial class ValueObjectsJsonContext : JsonSerializerContext
    {
    }
}
