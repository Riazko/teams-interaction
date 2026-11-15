using System.Text.RegularExpressions;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Core.Domain.Entities;
using TeamProject.Core.Domain.Results;
using TeamProject.Domain.Shared.Messages;
using TeamProject.Domain.ValueObjects.GitLab;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Integrations.GitLab.Contract;
using TeamProject.Integrations.GitLab.Contract.Models;
using TeamProject.Modules.Users.Contract;

namespace TeamProject.App.Services
{
    public partial class CreateGitLabWorkspaceService(
        ICoreDbContext dbContext,
        IUsersModule usersModule,
        IGitLabService gitLabService)
    {
        [GeneratedRegex("[^a-zA-Zа-яА-ЯёЁ\\d\\s_.]+", RegexOptions.Compiled)]
        private static partial Regex GitLabGroupNameRegex();

        private readonly static GitLabAccessLevel DEFAULT_ACCESS_LEVEL = GitLabAccessLevel.Developer;

        public async Task<Result> CreateGitLabWorkspaceAsync(IAuthenticatedUser user, InstanceId instanceId, CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(instanceId, cancellationToken);

            if (projectInstance is null)
            {
                return Result.Failure("Экземпляр проекта не найден");
            }

            if (projectInstance.Completed)
            {
                return Result.Failure(ErrorMessage.PROJECT_INSTANCE_COMPLETED);
            }

            var groupId = await ProcessGroupAsync(projectInstance, projectInstance.Number, projectInstance.Project.Title, cancellationToken);

            var members = await gitLabService.GetGroupMembersAsync(groupId, cancellationToken);

            var gitlabUserIds = new List<GitLabUserId>();

            gitlabUserIds.AddRange(await ProcessThematicGroupAsync(groupId, members, projectInstance.ThematicGroups.Main, cancellationToken));

            foreach (var tgroup in projectInstance.ThematicGroups.Additional)
            {
                gitlabUserIds.AddRange(await ProcessThematicGroupAsync(groupId, members, tgroup, cancellationToken));
            }

            var gitlabUsersForDeletion = members
                .ExceptBy(gitlabUserIds, x => x.GitLabUserId)
                .Where(member => member.GitLabAccessLevel != GitLabAccessLevel.Owner)
                .Select(member => member.GitLabUserId);

            foreach (var gitlabUserIdForDeletion in gitlabUsersForDeletion)
            {
                await gitLabService.DeleteGroupMemberAsync(groupId, gitlabUserIdForDeletion, cancellationToken);
            }

            return Result.Success();
        }

        private async Task<IEnumerable<GitLabUserId>> ProcessThematicGroupAsync(GitLabGroupId gitlabGroupId, IEnumerable<GitLabGroupMember> members, ProjectInstance.ProjectInstanceThematicGroup tgroup, CancellationToken cancellationToken)
        {
            var gitlabUserIds = new List<GitLabUserId>();

            if (tgroup.CuratorId is not null)
            {
                var curator = await tgroup.GetCuratorAsync(cancellationToken);

                var gitlabUserId = await usersModule.CreateGitLabAccountForUserAsync(curator.Guid, cancellationToken);

                if (gitlabUserId is not null)
                {
                    gitlabUserIds.Add(gitlabUserId);

                    await EnsureThatUserIsGroupMemberAsync(gitlabGroupId, members, gitlabUserId, GitLabAccessLevel.Maintainer, cancellationToken);
                }
            }

            foreach (var student in tgroup.Students) // TODO: распараллелить
            {
                var gitlabAccessLevel = student.IsTeamLeader() ? GitLabAccessLevel.Maintainer : DEFAULT_ACCESS_LEVEL;

                var studentPerson = await student.GetPersonAsync(cancellationToken);

                var gitlabUserId = await usersModule.CreateGitLabAccountForUserAsync(studentPerson.Guid, cancellationToken);

                if (gitlabUserId is not null)
                {
                    gitlabUserIds.Add(gitlabUserId);

                    await EnsureThatUserIsGroupMemberAsync(gitlabGroupId, members, gitlabUserId, gitlabAccessLevel, cancellationToken);
                }
            }

            return gitlabUserIds;
        }

        private async Task EnsureThatUserIsGroupMemberAsync(GitLabGroupId groupId, IEnumerable<GitLabGroupMember> members, GitLabUserId userId, GitLabAccessLevel accessLevel, CancellationToken cancellationToken)
        {
            var member = members.SingleOrDefault(member => member.GitLabUserId == userId);

            if (member is not null)
            {
                if (member.GitLabAccessLevel != GitLabAccessLevel.Owner)
                {
                    await gitLabService.UpdateGroupMemberAsync(groupId, userId, accessLevel, cancellationToken);
                }
            }
            else
            {
                await gitLabService.CreateGroupMemberAsync(groupId, userId, accessLevel, cancellationToken);
            }
        }

        private async Task<GitLabGroupId> ProcessGroupAsync(ProjectInstance projectInstance, InstanceNumber instanceNumber, string projectTitle, CancellationToken cancellationToken)
        {
            var groupNamePostfix = $" ({instanceNumber})";
            var groupNameMaxLength = 255 - groupNamePostfix.Length;

            var groupName = GitLabGroupNameRegex().Replace(projectTitle, string.Empty);

            if (groupNameMaxLength < groupName.Length)
            {
                groupName = groupName[..groupNameMaxLength];
            }

            groupName += groupNamePostfix;

            var gitlabGroup = new GitLabGroup()
            {
                Path = projectInstance.Id.ToString(),
                Name = groupName,
            };

            if (projectInstance.GitLabGroupId is not null)
            {
                await gitLabService.UpdateGroupAsync(projectInstance.GitLabGroupId, gitlabGroup, cancellationToken);
            }
            else
            {
                projectInstance.GitLabGroupId = await gitLabService.CreateGroupAsync(gitlabGroup, cancellationToken);

                await dbContext.SaveChangesAsync(cancellationToken);
            }

            return projectInstance.GitLabGroupId;
        }
    }
}
