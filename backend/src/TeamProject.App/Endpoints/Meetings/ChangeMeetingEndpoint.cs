using Microsoft.AspNetCore.Mvc;
using TeamProject.App.Repositories;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.Events;
using TeamProject.Domain.Shared.Messages;
using TeamProject.Domain.ValueObjects.Meeting;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Shared;
using TeamProject.Shared.DTO.Outgoing;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Endpoints.Meetings
{
    internal class ChangeMeetingEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPut("/api/v2/events/{meetingId}", HandleAsync)
                .RequireAuthorization()
                .WithTags("events")
                .WithSummary("Редактировать встречу")
                .Produces(StatusCodes.Status204NoContent);
        }

        private class ChangeMeetingRequest
        {
            public string? Title { get; set; }
            public DateOnly? Date { get; set; }
            public TimeOnly? BeginTime { get; set; }
            public TimeOnly? EndTime { get; set; }
            public string? Description { get; set; }
            public string? Location { get; set; }
            public IEnumerable<UserGuid>? ParticipantIds { get; set; }
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] MeetingId meetingId,
            [FromBody] ChangeMeetingRequest requestDTO,
            IEventRepository eventRepository,
            IEventBus eventBus,
            ICoreDbContext dbContext,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            List<string> validationErrors = [];

            if (string.IsNullOrEmpty(requestDTO.Title))
            {
                validationErrors.Add("Не заполнено название");
            }
            else if (CalendarEvent.TITLE_MAX_LENGTH < requestDTO.Title.Length)
            {
                validationErrors.Add($"Превышено разрешенное количество символов ({CalendarEvent.TITLE_MAX_LENGTH}) для поля \"Название\"");
            }

            if (string.IsNullOrEmpty(requestDTO.Description))
            {
                // validationErrors.Add("Не заполнено описание");
            }
            else if (CalendarEvent.DESCRIPTION_MAX_LENGTH < requestDTO.Description.Length)
            {
                validationErrors.Add($"Превышено разрешенное количество символов ({CalendarEvent.DESCRIPTION_MAX_LENGTH}) для поля \"Описание\"");
            }

            if (string.IsNullOrEmpty(requestDTO.Location))
            {
                validationErrors.Add("Не указано место проведения");
            }

            if (!requestDTO.Date.HasValue)
            {
                validationErrors.Add("Не указана дата");
            }

            if (!requestDTO.BeginTime.HasValue)
            {
                validationErrors.Add("Не указано время начала");
            }

            if (!requestDTO.EndTime.HasValue)
            {
                validationErrors.Add("Не указано время окончания");
            }

            if (requestDTO.BeginTime.HasValue && requestDTO.EndTime.HasValue && (requestDTO.EndTime.Value < requestDTO.BeginTime.Value))
            {
                validationErrors.Add("Время начала не может быть позже времени окончания");
            }

            if (requestDTO.ParticipantIds is null || !requestDTO.ParticipantIds.Any())
            {
                validationErrors.Add("Не выбрано ни одного участника");
            }

            if (0 < validationErrors.Count)
            {
                return Results.BadRequest(new FailureDTO(string.Join(";\n", validationErrors)));
            }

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

            if (!projectInstance.HasPermissionToChangeMeeting(user, meeting))
            {
                return Results.Forbid();
            }

            if (projectInstance.Completed)
            {
                return Results.UnprocessableEntity(new FailureDTO(ErrorMessage.PROJECT_INSTANCE_COMPLETED));
            }

            if (!requestDTO.ParticipantIds!.All(userId => projectInstance.IsUserACurator(userId) || projectInstance.IsUserAParticipant(userId)))
            {
                return Results.UnprocessableEntity(new FailureDTO("Нельзя приглашать участников из других команд"));
            }

            meeting.SetTitle(requestDTO.Title!);
            meeting.ChangeDateTimeRange(requestDTO.Date!.Value, new TimeRange(requestDTO.BeginTime!.Value, requestDTO.EndTime!.Value));
            meeting.SetParticipantIds(requestDTO.ParticipantIds!);
            meeting.SetDescription(requestDTO.Description);
            meeting.SetLocation(requestDTO.Location);

            await eventRepository.UpdateAsync(meeting, cancellationToken);

            var meetingChanged = new MeetingChanged(user.Guid, meeting.Id, meeting.InstanceId, meeting.Title, meeting.BeginDate, meeting.TimeRange, meeting.ParticipantIds)
            {
                Description = meeting.Description,
                Location = meeting.Location,
            };
            await eventBus.PublishAsync(meetingChanged, cancellationToken);

            return Results.NoContent();
        }
    }
}
