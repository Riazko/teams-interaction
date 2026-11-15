using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.Core.Domain.Auth;
using TeamProject.Domain.ValueObjects.Meeting;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.Meetings
{
    internal class GetMeetingEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/events/{meetingId}", HandleAsync)
                .RequireAuthorization()
                .WithTags("events")
                .WithSummary("Получить встречу")
                .Produces(StatusCodes.Status200OK, typeof(GetMeetingResponse));
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] MeetingId meetingId,
            IAuthenticatedUser user,
            TeamProjectDbContext dbContext,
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

            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(meeting.InstanceId, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            if (!projectInstance.HasPermissionToView(user))
            {
                return Results.Forbid();
            }

            var isEditableByCurrentUser = !projectInstance.Completed && projectInstance.HasPermissionToChangeMeeting(user, meeting);

            var participants = await meeting.GetParticipantsAsync(cancellationToken);

            var participantsDto = participants.Select(participant =>
            {
                var participantDto = new MeetingParticipantDTO(participant.Guid, participant.FullName, participant.AvatarUrl?.ToString());

                string? role = null;

                if (projectInstance.Kind == ProjectKind.INTERPROGRAM && projectInstance.IsUserTheMainCurator(participant.Guid))
                {
                    role = "Главный куратор проекта";
                }
                else if (projectInstance.IsUserACurator(participant.Guid))
                {
                    role = "Куратор проекта";
                }

                if (role is not null)
                {
                    participantDto.Role = role;
                }

                return participantDto;
            });

            var creator = await meeting.GetCreatorAsync(cancellationToken);

            var dto = new GetMeetingResponse(meeting.Title, meeting.BeginDate, meeting.BeginTime ?? TimeOnly.MinValue, meeting.EndTime ?? TimeOnly.MaxValue, participantsDto)
            {
                Description = meeting.Description,
                Location = meeting.Location,
                AuthorName = creator.FullName,
                IsEditable = isEditableByCurrentUser,
            };

            return Results.Ok(dto);
        }

        private record GetMeetingResponse(string Title, DateOnly Date, TimeOnly BeginTime, TimeOnly EndTime, IEnumerable<MeetingParticipantDTO> Participants)
        {
            public string? Description { get; set; }
            public string? Location { get; set; }
            public string? AuthorName { get; set; }
            public bool IsEditable { get; set; }
        }

        private record MeetingParticipantDTO(UserGuid Id, string Fullname, string? Photo)
        {
            public string? Role { get; set; }
        }
    }
}
