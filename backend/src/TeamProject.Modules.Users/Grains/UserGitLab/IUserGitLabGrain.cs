using TeamProject.Domain.ValueObjects.GitLab;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.Modules.Users.Grains.UserGitLab
{
    /// <summary>
    /// Сервис для обмена информацией о пользователе с GitLab
    /// </summary>
    [Alias("UserGitLab")]
    public interface IUserGitLabGrain : IGrainWithGuidKey
    {
        /// <summary>
        /// Создать аккаунт для пользователя в GitLab
        /// </summary>
        /// <remarks>При успешном выполнении обновит данные пользователя</remarks>
        Task<GitLabUserId?> CreateGitLabAccountAsync(UserGuid userGuid, CancellationToken cancellationToken = default);
    }
}
