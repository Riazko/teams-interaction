using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.Meetings
{
    public class GetMeetingsPageEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/project-instances/{id}/pages/meetings", HandleAsync)
                .RequireAuthorization()
                .WithTags("project-instances")
                .WithSummary("Получить встречи проекта")
                .Produces(StatusCodes.Status200OK, typeof(GetMeetingsResponse));
        }

        private record GetMeetingsPermissionsDTO(bool CanCreateMeeting, bool CanCreateProjectProtection);
        private record GetMeetingsResponse(IEnumerable<GetMeetingsResponseItem> Meetings, bool CanCreate, GetMeetingsPermissionsDTO Permissions);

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

            var meetings = await dbContext.Events
                .AsNoTracking()
                .Where(x => x.InstanceId == id)
                .ToArrayAsync(cancellationToken);

            List<GetMeetingsResponseItem> meetingsDto = [];
            meetingsDto.AddRange(meetings.Select(MapEntityToDto));

            var protection = projectInstance.GetProtection();

            if (await protection.ExistsAsync(cancellationToken))
            {
                var protectionDetails = await protection.GetDetailsAsync(cancellationToken);

                meetingsDto.Add(new GetMeetingsResponseItem("protection", "Защита проекта", protectionDetails.Date.ToDateTime(protectionDetails.TimeRange.Beginning), protectionDetails.Date.ToDateTime(protectionDetails.TimeRange.Ending)));
            }

            var canCreateMeeting = !projectInstance.Completed && projectInstance.HasPermissionToCreateMeeting(user);
            var canCreateProtection = !projectInstance.Completed && projectInstance.HasPermissionToSaveProjectProtection(user);

            var permissionsDTO = new GetMeetingsPermissionsDTO(canCreateMeeting, canCreateProtection);

            return Results.Ok(new GetMeetingsResponse(meetingsDto, canCreateMeeting, permissionsDTO));
        }

        private static GetMeetingsResponseItem MapEntityToDto(CalendarEvent @event)
        {
            DateTime dt1 = @event.BeginDate.ToDateTime(@event.BeginTime ?? TimeOnly.MinValue);
            DateTime? dt2 = @event.EndDate.HasValue ? @event.EndDate.Value.ToDateTime(@event.EndTime ?? TimeOnly.MinValue) : null;

            return new GetMeetingsResponseItem(@event.Id.ToString(), @event.Title, dt1, dt2);
        }
    }
}
