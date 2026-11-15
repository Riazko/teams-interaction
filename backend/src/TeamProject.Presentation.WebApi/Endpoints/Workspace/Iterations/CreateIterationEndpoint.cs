using Microsoft.Extensions.Logging;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Domain.Events;
using TeamProject.Domain.Shared.Exceptions;
using TeamProject.Domain.Shared.Messages;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Shared;
using TeamProject.Shared.DTO.Outgoing;
using TeamProject.Shared.EventBus;

namespace TeamProject.Presentation.WebApi.Endpoints.Workspace.Iterations
{
    public class CreateIterationEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPost("/api/v2/workspaces/{instanceId}/iterations", HandleAsync)
                .RequireAuthorization()
                .WithTags("iterations");
        }

        private class CreateIterationRequest
        {
            public string? Title { get; set; }
            public string? Description { get; set; }
            public DateOnly? Beginning { get; set; }
            public DateOnly? Ending { get; set; }
        }

        private class CreateIterationResponse(IterationId id, string title, DateRange dates)
        {
            public IterationId Id { get; set; } = id;
            public string Title { get; set; } = title;
            public string? Description { get; set; }
            public DateRange Dates { get; set; } = dates;
            public bool CanChange { get; set; }
            public bool CanDelete { get; set; }
            public bool CanCreateTask { get; set; }
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] InstanceId instanceId,
            [FromBody] CreateIterationRequest requestDTO,
            IEventBus eventBus,
            ICoreDbContext dbContext,
            ILoggerFactory loggerFactory,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            var logger = loggerFactory.CreateLogger("events");

            if (string.IsNullOrEmpty(requestDTO.Title))
            {
                return Results.BadRequest(new FailureDTO("Не указано название итерации"));
            }
            else if (255 < requestDTO.Title.Length)
            {
                return Results.BadRequest(new FailureDTO("Название итерации должно не превышать 255 символов"));
            }

            if (!requestDTO.Beginning.HasValue || !requestDTO.Ending.HasValue)
            {
                return Results.BadRequest(new FailureDTO("Не указан период проведения итерации"));
            }

            var livePeriod = new DateRange(requestDTO.Beginning.Value, requestDTO.Ending.Value);

            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(instanceId, cancellationToken) ?? throw new EntityDoesNotExistException("Project instance does not exist");

            var availability = projectInstance.CanCreateIteration(user);

            if (!availability)
            {
                return Results.UnprocessableEntity(new FailureDTO(availability.Reasons));
            }

            if (projectInstance.Iterations.Any(x => x.Title.Equals(requestDTO.Title, StringComparison.OrdinalIgnoreCase)))
            {
                return Results.BadRequest(new FailureDTO("Итерация с таким названием уже существует"));
            }

            // создавать итерации в прошлом могут только админы
            if (!user.IsAdmin && IsDatesInThePast(livePeriod))
            {
                return Results.BadRequest(new FailureDTO("Период выполнения создаваемой итерации должен быть не ранее текущей даты"));
            }

            if (!projectInstance.IsItPossibleToCreateTheIterationAsync(livePeriod))
            {
                return Results.BadRequest(new FailureDTO("Период выполнения этой итерации пересекается с периодом выполнения другой итерации"));
            }

            var iteration = projectInstance.AddIteration(user.Guid, requestDTO.Title, requestDTO.Description, livePeriod);

            await dbContext.SaveChangesAsync(cancellationToken);

            logger.LogInformation("The iteration {iterationId} was created by the user [{userId}]", iteration.Id, user.Guid);

            await eventBus.PublishAsync(new IterationCreated(user.Guid, iteration.Id, projectInstance.Id, iteration.Title, iteration.LivePeriod), cancellationToken);

            var dto = new CreateIterationResponse(iteration.Id, iteration.Title, iteration.LivePeriod);

            return Results.Created(string.Empty, dto);
        }

        private static bool IsDatesInThePast(DateRange dateRange)
        {
            var today = DateOnly.FromDateTime(DateTime.Now);

            return dateRange.Beginning < today || dateRange.Ending < today;
        }
    }
}
