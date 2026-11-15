using Microsoft.AspNetCore.Mvc;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Domain.Shared.Messages;
using TeamProject.Domain.ValueObjects.GitLab;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Integrations.GitLab.Contract;
using TeamProject.Modules.Users.Contract;
using TeamProject.Shared;
using TeamProject.Shared.DTO.Outgoing;

namespace TeamProject.App.Endpoints.Participants
{
    internal class ChangeParticipantGitLabRoleEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPut("/api/v2/workspaces/{instanceId}/users/{userId}/git/role", HandleAsync)
                .RequireAuthorization()
                .WithSummary("Назначить роль в GitLab участнику проекта")
                .WithTags("workspaces")
                .Produces(StatusCodes.Status204NoContent);
        }

        private record ChangeParticipantGitLabRoleRequest(int? AccessLevelId);

        private static async Task<IResult> HandleAsync(
            [FromRoute] InstanceId instanceId,
            [FromRoute] UserGuid userId,
            [FromBody] ChangeParticipantGitLabRoleRequest requestDTO,
            ICoreDbContext dbContext,
            IUsersModule usersModule,
            IGitLabService gitLabService,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            if (!requestDTO.AccessLevelId.HasValue)
            {
                return Results.BadRequest(new FailureDTO("Некорректное значение уровня доступа"));
            }

            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(instanceId, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            if (projectInstance.Completed)
            {
                return Results.UnprocessableEntity(new FailureDTO(ErrorMessage.PROJECT_INSTANCE_COMPLETED));
            }

            var canChange = user.IsAdmin || projectInstance.IsUserACurator(user.Guid);

            if (!canChange)
            {
                return Results.Forbid();
            }

            if (projectInstance.GitLabGroupId is null)
            {
                return Results.NotFound();
            }

            var isUserInProject = projectInstance.IsUserACurator(userId) || projectInstance.IsUserAParticipant(userId);

            if (!isUserInProject)
            {
                return Results.NotFound();
            }

            var participantUser = await usersModule.GetPersonByGuidAsync(userId, cancellationToken);

            if (participantUser is null)
            {
                return Results.NotFound();
            }

            if (participantUser.GitLabId is null)
            {
                return Results.NotFound();
            }

            await gitLabService.UpdateGroupMemberAsync(projectInstance.GitLabGroupId, participantUser.GitLabId, GitLabAccessLevel.Load(requestDTO.AccessLevelId.Value), cancellationToken);

            return Results.NoContent();
        }
    }
}
