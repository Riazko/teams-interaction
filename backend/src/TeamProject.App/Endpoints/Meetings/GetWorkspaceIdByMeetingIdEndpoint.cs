using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.Core.Domain.Auth;
using TeamProject.Domain.ValueObjects.Meeting;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.Meetings
{
    internal class GetWorkspaceIdByMeetingIdEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/events/{meetingId}/workspace", HandleAsync)
                .RequireAuthorization()
                .WithTags("events")
                .WithSummary("Получить идентификатор экземпляра проекта по идентификатору встречи")
                .Produces(StatusCodes.Status200OK, typeof(WorkspaceIdDTO));
        }

        private record WorkspaceIdDTO(InstanceId WorkspaceId);

        private static async Task<IResult> HandleAsync(
            [FromRoute] MeetingId meetingId,
            TeamProjectDbContext dbContext,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            var meeting = await dbContext.Events
                .AsNoTracking()
                .Where(x => x.Id == meetingId)
                .SingleOrDefaultAsync(cancellationToken);

            if (meeting is null)
            {
                return Results.NotFound();
            }

            return Results.Ok(new WorkspaceIdDTO(meeting.InstanceId));
        }
    }
}
