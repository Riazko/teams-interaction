using Microsoft.AspNetCore.Mvc;
using TeamProject.App.Repositories;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.Shared.Messages;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Shared;
using TeamProject.Shared.DTO.Outgoing;

namespace TeamProject.App.Endpoints.Meetings
{
    internal class CreateMeetingEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPost("/api/v2/workspaces/{instanceId}/events", HandleAsync)
                .RequireAuthorization()
                .WithTags("workspaces")
                .WithSummary("Создать встречу")
                .Produces(StatusCodes.Status204NoContent);
        }

        private class CreateMeetingRequest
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
            [FromRoute] InstanceId instanceId,
            [FromBody] CreateMeetingRequest requestDTO,
            IEventRepository eventRepository,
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

            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(instanceId, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            if (!projectInstance.HasPermissionToCreateMeeting(user))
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

            var meeting = CalendarEvent.Create(
                instanceId,
                user.Guid,
                requestDTO.Title!,
                requestDTO.Date!.Value,
                new TimeRange(requestDTO.BeginTime!.Value, requestDTO.EndTime!.Value),
                requestDTO.ParticipantIds!,
                requestDTO.Description,
                requestDTO.Location);

            await eventRepository.AddAsync(meeting, cancellationToken);

            return Results.NoContent();
        }
    }
}
