using Microsoft.AspNetCore.Mvc;
using TeamProject.App.Repositories;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Domain.Events;
using TeamProject.Domain.Shared.Messages;
using TeamProject.Domain.ValueObjects.Meeting;
using TeamProject.Shared;
using TeamProject.Shared.DTO.Outgoing;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Endpoints.Meetings
{
    internal class DeleteMeetingEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapDelete("/api/v2/events/{meetingId}", HandleAsync)
                .RequireAuthorization()
                .WithTags("events")
                .WithSummary("Удалить встречу")
                .Produces(StatusCodes.Status204NoContent);
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] MeetingId meetingId,
            IEventRepository eventRepository,
            IEventBus eventBus,
            ICoreDbContext dbContext,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            var meeting = await eventRepository.GetByIdAsync(meetingId, cancellationToken);

            if (meeting is null)
            {
                return Results.NotFound();
            }

            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(meeting.InstanceId, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            if (!projectInstance.HasPermissionToDeleteMeeting(user, meeting))
            {
                return Results.Forbid();
            }

            if (projectInstance.Completed)
            {
                return Results.UnprocessableEntity(new FailureDTO(ErrorMessage.PROJECT_INSTANCE_COMPLETED));
            }

            await eventRepository.RemoveAsync(meeting, cancellationToken);

            await eventBus.PublishAsync(new MeetingDeleted(meeting.Id), cancellationToken);

            return Results.NoContent();
        }
    }
}
