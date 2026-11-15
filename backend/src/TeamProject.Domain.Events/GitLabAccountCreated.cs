using TeamProject.Domain.ValueObjects.GitLab;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Shared.EventBus;

namespace TeamProject.Domain.Events
{
    public record GitLabAccountCreated(UserGuid UserId, GitLabUserId GitLabUserId) : IEvent;
}
