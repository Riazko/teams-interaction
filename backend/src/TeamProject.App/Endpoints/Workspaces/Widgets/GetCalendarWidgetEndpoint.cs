using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.App.Repositories;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Modules.Protections.Contract.Models;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.Workspaces.Widgets
{
    internal class GetCalendarWidgetEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/workspaces/{instanceId}/widgets/calendar", HandleAsync)
                .RequireAuthorization()
                .WithTags("workspaces")
                .WithSummary("Получение данных для виджета \"Календарь\"")
                .Produces(StatusCodes.Status200OK, typeof(GetCalendarWidgetResponse));
        }

        private record GetCalendarWidgetResponse(GetCalendarWidgetResponseItem Today, GetCalendarWidgetResponseItem? Upcoming, GetCalendarWidgetResponseItem? Following);

        private record GetCalendarWidgetResponseItem(DateOnly Date, IEnumerable<string> Events);

        private static async Task<IResult> HandleAsync(
            [FromRoute] InstanceId instanceId,
            IEventRepository eventRepository,
            TeamProjectDbContext dbContext,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(instanceId, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            if (!projectInstance.HasPermissionToView(user))
            {
                return Results.Forbid();
            }
            var today = DateOnly.FromDateTime(DateTime.Now.Date);

            var events = await eventRepository.GetByInstanceIdAsync(instanceId, cancellationToken); //.Where(x => today <= x.BeginDate);

            var protection = projectInstance.GetProtection();

            var protectionDetails = await protection.ExistsAsync(cancellationToken) ? await protection.GetDetailsAsync(cancellationToken) : null;

            var eventsByDates = GetEventsGroupedByDate(events, protectionDetails);
            var dates = eventsByDates.Keys.OrderBy(x => x);

            DateOnly? upcomingDate = GetNextDate(dates, today);

            DateOnly? followingDate = upcomingDate.HasValue
                ? GetNextDate(dates, upcomingDate.Value)
                : null;

            var dtoToday = new GetCalendarWidgetResponseItem(today, eventsByDates.TryGetValue(today, out var titles) ? titles : []);

            var dtoUpcoming = upcomingDate.HasValue ? new GetCalendarWidgetResponseItem(upcomingDate.Value, eventsByDates[upcomingDate.Value]) : null;

            var dtoFollowing = followingDate.HasValue ? new GetCalendarWidgetResponseItem(followingDate.Value, eventsByDates[followingDate.Value]) : null;

            return Results.Ok(new GetCalendarWidgetResponse(dtoToday, dtoUpcoming, dtoFollowing));
        }

        private static Dictionary<DateOnly, List<string>> GetEventsGroupedByDate(IEnumerable<CalendarEvent> events, ProjectProtection? protection)
        {
            var result = new Dictionary<DateOnly, List<string>>();

            foreach (var @event in events)
            {
                if (result.TryGetValue(@event.Date, out List<string>? value))
                {
                    value.Add(@event.Title);
                }
                else
                {
                    result.Add(@event.Date, [@event.Title]);
                }
            }

            if (protection is not null)
            {
                if (result.TryGetValue(protection.Date, out List<string>? value))
                {
                    value.Add("Защита проекта");
                }
                else
                {
                    result.Add(protection.Date, ["Защита проекта"]);
                }
            }

            return result;
        }

        private static DateOnly? GetNextDate(IOrderedEnumerable<DateOnly> dates, DateOnly date)
        {
            return dates
                .Cast<DateOnly?>()
                .FirstOrDefault(x => date < x);
        }
    }
}
