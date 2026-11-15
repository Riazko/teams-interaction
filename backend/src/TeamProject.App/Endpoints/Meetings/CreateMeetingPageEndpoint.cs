using Microsoft.AspNetCore.Mvc;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.Core.Domain.Auth;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.Meetings
{
    public class CreateMeetingPageEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/workspaces/{id}/pages/meetings/creation", HandleAsync)
                .RequireAuthorization()
                .WithTags("workspaces")
                .WithSummary("Получить данные для создания встречи проекта")
                .Produces(StatusCodes.Status200OK, typeof(CreateMeetingPageResponse));
        }

        private record CreateMeetingPageResponse(CreateMeetingPagePermissionsDTO Permissions);
        private record CreateMeetingPagePermissionsDTO(bool CanCreateMeeting, bool CanCreateProjectProtection);

        private record GetMeetingsResponseItem(string Id, string Title, DateTime Beginning, DateTime? Ending);

        private static async Task<IResult> HandleAsync(
            [FromRoute] InstanceId id,
            TeamProjectDbContext dbContext,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(id, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            if (!projectInstance.HasPermissionToView(user))
            {
                return Results.Forbid();
            }

            var canCreateMeeting = !projectInstance.Completed && projectInstance.HasPermissionToCreateMeeting(user);
            var canCreateProtection = !projectInstance.Completed && projectInstance.HasPermissionToSaveProjectProtection(user);

            var permissionsDTO = new CreateMeetingPagePermissionsDTO(canCreateMeeting, canCreateProtection);

            return Results.Ok(new CreateMeetingPageResponse(permissionsDTO));
        }
    }
}
