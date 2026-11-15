using TeamProject.Core.Domain.DbContexts;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Shared;

namespace TeamProject.Presentation.WebApi.Endpoints.Workspace
{
    internal class GetWorkspaceBriefInfoEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/workspaces/{id}", HandleAsync)
                .RequireAuthorization()
                .WithTags("workspaces")
                .WithSummary("Получить краткую информацию об экземпляре проекта")
                .Produces(StatusCodes.Status200OK);
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] InstanceId id,
            ICoreDbContext dbContext,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(id, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            var dtoProject = new WorkspaceProjectDTO(projectInstance.Project.Title, projectInstance.Project.PassportNumber.Value);

            var dtoPermissions = new WorkspacePermissionsDTO()
            {
                CanCreateIteration = projectInstance.CanCreateIteration(user),
                CanCreateEvent = projectInstance.CanCreateMeeting(user),
                CanCreateMessage = projectInstance.CanCreateDiscussionMessage(user),
                CanGrade = user.IsAdmin || projectInstance.IsUserACurator(user.Guid) || projectInstance.IsUserAParticipant(user.Guid) || projectInstance.IsUserAProgramHead(user.Guid),
                CanViewGradingDetails = user.IsReader || projectInstance.IsUserACurator(user.Guid) || projectInstance.IsUserAProgramHead(user.Guid),
                IsExpert = projectInstance.IsUserAnExpert(user.Guid),
            };

            var dtoRoles = new WorkspaceRolesDTO()
            {
                IsCurator = projectInstance.IsUserACurator(user.Guid),
                IsMainCurator = projectInstance.IsUserTheMainCurator(user.Guid),
                IsProgramHead = projectInstance.IsUserAProgramHead(user.Guid),
                IsMainProgramHead = projectInstance.IsUserTheMainProgramHead(user.Guid),
                IsStudent = projectInstance.IsUserAParticipant(user.Guid),
                IsTeamAdminStudent = projectInstance.IsUserTheAdministrator(user.Guid),
                IsTeamLeaderStudent = projectInstance.IsUserTheTeamLeader(user.Guid),
                IsExpert = projectInstance.IsUserAnExpert(user.Guid),
                IsCustomer = projectInstance.IsUserTheCustomer(user.Guid),
            };

            return Results.Ok(new WorkspaceDTO(projectInstance.Id.Value, dtoProject, projectInstance.Number.Value, dtoPermissions, dtoRoles));
        }

        private record WorkspaceDTO(Guid Id, WorkspaceProjectDTO Project, int InstanceNumber, WorkspacePermissionsDTO Permissions, WorkspaceRolesDTO Roles);

        private record WorkspaceProjectDTO(string Title, string PassportNumber);

        private class WorkspacePermissionsDTO
        {
            public bool CanCreateIteration { get; init; }
            public bool CanCreateMessage { get; init; }
            public bool CanCreateEvent { get; init; }
            public bool CanGrade { get; init; }
            /// <summary>
            /// Можно просматривать детализацию оценок
            /// </summary>
            public bool CanViewGradingDetails { get; init; }
            public bool IsExpert { get; init; }
        }

        private class WorkspaceRolesDTO
        {
            public bool IsCurator { get; init; }
            public bool IsMainCurator { get; init; }
            public bool IsProgramHead { get; init; }
            public bool IsMainProgramHead { get; init; }
            public bool IsStudent { get; init; }
            public bool IsTeamLeaderStudent { get; init; }
            public bool IsTeamAdminStudent { get; init; }
            public bool IsExpert { get; init; }
            public bool IsCustomer { get; init; }
        }
    }
}
