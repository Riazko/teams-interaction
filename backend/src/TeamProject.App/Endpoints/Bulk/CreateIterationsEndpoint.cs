using Microsoft.AspNetCore.Mvc;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.Events;
using TeamProject.Domain.Shared.Exceptions;
using TeamProject.Domain.Shared.Messages;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Shared;
using TeamProject.Shared.DTO.Outgoing;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Endpoints.Bulk
{
    internal class CreateIterationsEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPost("/api/v2/iterations", HandleAsync)
                .RequireAuthorization()
                .WithTags("iterations");
        }

        private class CreateIterationsRequest
        {
            public IEnumerable<InstanceId>? ProjectInstanceIds { get; set; }
            public string? Title { get; set; }
            public string? Description { get; set; }
            public DateOnly? Beginning { get; set; }
            public DateOnly? Ending { get; set; }
        }

        private static async Task<IResult> HandleAsync(
            [FromBody] CreateIterationsRequest requestDTO,
            IEventBus eventBus,
            ICoreDbContext dbContext,
            ILoggerFactory loggerFactory,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            var logger = loggerFactory.CreateLogger("events");

            if (requestDTO.ProjectInstanceIds is null)
            {
                return Results.BadRequest(new FailureDTO("Не указаны идентификаторы экземпляров проектов"));
            }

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

            List<Iteration> createdIterations = [];

            foreach (var instanceId in requestDTO.ProjectInstanceIds)
            {
                var projectInstance = await dbContext.GetProjectInstanceByIdAsync(instanceId, cancellationToken) ?? throw new EntityDoesNotExistException("Project instance does not exist");

                var availability = projectInstance.CanCreateIteration(user);

                if (!availability)
                {
                    return Results.UnprocessableEntity(new FailureDTO(availability.Reasons));
                }

                var errorPrefix = $"В проекте «{projectInstance.Project.Title}» ({projectInstance.Number})";

                if (projectInstance.Iterations.Any(x => x.Title.Equals(requestDTO.Title, StringComparison.OrdinalIgnoreCase)))
                {
                    return Results.BadRequest(new FailureDTO($"{errorPrefix} итерация с таким названием уже существует"));
                }

                // создавать итерации в прошлом могут только админы
                if (!user.IsAdmin && IsDatesInThePast(livePeriod))
                {
                    return Results.BadRequest(new FailureDTO($"{errorPrefix} период выполнения создаваемой итерации должен быть не ранее текущей даты"));
                }

                if (!projectInstance.IsItPossibleToCreateTheIterationAsync(livePeriod))
                {
                    return Results.BadRequest(new FailureDTO($"{errorPrefix} период выполнения этой итерации пересекается с периодом выполнения другой итерации"));
                }

                var iteration = projectInstance.AddIteration(user.Guid, requestDTO.Title, requestDTO.Description, livePeriod);

                createdIterations.Add(iteration);
            }

            await dbContext.SaveChangesAsync(cancellationToken);

            foreach (var iteration in createdIterations)
            {
                logger.LogInformation("The iteration {iterationId} was created by the user [{userId}]", iteration.Id, user.Guid);

                await eventBus.PublishAsync(new IterationCreated(user.Guid, iteration.Id, iteration.InstanceId, iteration.Title, iteration.LivePeriod), cancellationToken);
            }

            return Results.NoContent();
        }

        private static bool IsDatesInThePast(DateRange dateRange)
        {
            var today = DateOnly.FromDateTime(DateTime.Now);

            return dateRange.Beginning < today || dateRange.Ending < today;
        }
    }
}
