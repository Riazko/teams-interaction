using Microsoft.Extensions.Logging;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Domain.Shared.Exceptions;
using TeamProject.Domain.Shared.Messages;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Shared;
using TeamProject.Shared.DTO.Outgoing;

namespace TeamProject.Presentation.WebApi.Endpoints.Iteration
{
    public class ChangeIterationEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPut("/api/v2/iterations/{iterationId}", HandleAsync)
                .RequireAuthorization()
                .WithTags("iterations");
        }

        private class ChangeIterationRequest
        {
            public string? Title { get; set; }
            public string? Description { get; set; }
            public DateOnly? Beginning { get; set; }
            public DateOnly? Ending { get; set; }
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] IterationId iterationId,
            [FromBody] ChangeIterationRequest requestDTO,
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

            var projectInstance = await dbContext.GetProjectInstanceByIterationIdAsync(iterationId, cancellationToken) ?? throw new EntityDoesNotExistException("Project instance does not exist");

            if (projectInstance.Completed)
            {
                return Results.UnprocessableEntity(new FailureDTO(ErrorMessage.PROJECT_INSTANCE_COMPLETED));
            }

            if (projectInstance.GradingClosed)
            {
                return Results.UnprocessableEntity(new FailureDTO(ErrorMessage.GRADING_MANUALLY_CLOSED));
            }

            var iteration = projectInstance.Iterations.Single(x => x.Id == iterationId);

            var availability = projectInstance.CanChangeIteration(user, iteration);

            if (!availability)
            {
                return Results.UnprocessableEntity(new FailureDTO(availability.Reasons));
            }

            if (projectInstance.Iterations.Where(x => x.Id != iteration.Id).Any(x => x.Title.Equals(requestDTO.Title, StringComparison.OrdinalIgnoreCase)))
            {
                return Results.UnprocessableEntity(new FailureDTO("Итерация с таким названием уже существует"));
            }

            var today = DateOnly.FromDateTime(DateTime.Now);

            // запретить менять дату начала, если не админ и итерация уже началась
            if (iteration.Beginning < today)
            {
                if (!user.IsAdmin && iteration.Beginning != livePeriod.Beginning)
                {
                    return Results.UnprocessableEntity(new FailureDTO("Дата начала итерации не может быть изменена"));
                }
            }

            // запретить менять дату окончания, если не админ и итерация уже завершилась, либо при попытке установить дату завершения задним числом
            if (iteration.Ending < today || livePeriod.Ending < today)
            {
                if (!user.IsAdmin && iteration.Ending != livePeriod.Ending)
                {
                    return Results.UnprocessableEntity(new FailureDTO("Дата окончания итерации не может быть изменена"));
                }
            }

            if (!projectInstance.IsItPossibleToUpdateTheIterationDatesAsync(iteration.Id, livePeriod))
            {
                return Results.UnprocessableEntity(new FailureDTO("Период выполнения этой итерации пересекается с периодом выполнения другой итерации"));
            }

            projectInstance.ChangeIteration(user.Guid, iterationId, requestDTO.Title, requestDTO.Description, livePeriod);

            await dbContext.SaveChangesAsync(cancellationToken);

            logger.LogInformation("The iteration {iterationId} was changed by the user [{userId}]", iterationId, user.Guid);

            return Results.NoContent();
        }
    }
}
