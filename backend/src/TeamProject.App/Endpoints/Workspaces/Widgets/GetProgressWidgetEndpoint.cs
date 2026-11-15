using Microsoft.AspNetCore.Mvc;
using TeamProject.App.Repositories;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.Task;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.Workspaces.Widgets
{
    internal class GetProgressWidgetEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/workspaces/{instanceId}/widgets/progress", HandleAsync)
                .RequireAuthorization()
                .WithTags("workspaces")
                .WithSummary("Получение данных для виджета \"Прогресс\"")
                .Produces(StatusCodes.Status200OK, typeof(GetProgressWidgetResponse));
        }

        private record GetProgressWidgetResponse(IEnumerable<GetProgressWidgetResponseItem> Iterations);

        private static async Task<IResult> HandleAsync(
            [FromRoute] InstanceId instanceId,
            ITaskRepository taskRepository,
            ICoreDbContext dbContext,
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
            var iterationIds = projectInstance.Iterations.Select(x => x.Id);

            var tasks = await taskRepository.GetByIterationIdAsync(iterationIds, cancellationToken);

            var totalNumberOfTasks = tasks
                .GroupBy(x => x.IterationId)
                .Select(x => new
                {
                    IterationId = x.Key,
                    NumberOfTasks = x.Count(),
                })
                .ToDictionary(x => x.IterationId, x => x.NumberOfTasks);

            var numberOfCompletedTasks = tasks
                .Where(x => x.Status == TaskState.COMPLETED)
                .GroupBy(x => x.IterationId)
                .Select(x => new
                {
                    IterationId = x.Key,
                    NumberOfTasks = x.Count(),
                })
                .ToDictionary(x => x.IterationId, x => x.NumberOfTasks);

            var today = DateOnly.FromDateTime(DateTime.Now);

            var iterationsDto = projectInstance.Iterations.Select(iteration =>
            {
                var iterationState = GetIterationState(today, iteration.LivePeriod);

                return new GetProgressWidgetResponseItem(iteration.Title, iteration.LivePeriod, iterationState)
                {
                    TotalNumberOfTasks = totalNumberOfTasks.TryGetValue(iteration.Id, out int value1) ? value1 : 0,
                    NumberOfCompletedTasks = numberOfCompletedTasks.TryGetValue(iteration.Id, out int value2) ? value2 : 0,
                };
            });

            return Results.Ok(new GetProgressWidgetResponse(iterationsDto));
        }

        private static ProgressWidgetIterationStateDTO GetIterationState(DateOnly today, DateRange dateRange)
        {
            if (dateRange.IsInRange(today))
            {
                return ProgressWidgetIterationStateDTO.Executing;
            }
            else if (dateRange.IsBefore(today))
            {
                return ProgressWidgetIterationStateDTO.Completed;
            }
            else
            {
                return ProgressWidgetIterationStateDTO.Scheduled;
            }
        }

        /// <summary>
        /// Информация о прогрессе выполнения задач в итерации
        /// </summary>
        private class GetProgressWidgetResponseItem(string title, DateRange dates, ProgressWidgetIterationStateDTO state)
        {

            /// <summary>
            /// Название итерации
            /// </summary>
            public string Title { get; } = title;

            /// <summary>
            /// Период выполнения итерации
            /// </summary>
            public DateRange Dates { get; } = dates;

            /// <summary>
            /// Общее количество задач
            /// </summary>
            public int TotalNumberOfTasks { get; set; }

            /// <summary>
            /// Количество выполненных задач
            /// </summary>
            public int NumberOfCompletedTasks { get; set; }

            /// <summary>
            /// Состояние итерации (завершена/выполняется/запланирована)
            /// </summary>
            public string State => state.ToString();
        }

        private class ProgressWidgetIterationStateDTO
        {
            private readonly string value;

            private ProgressWidgetIterationStateDTO(string value)
            {
                this.value = value;
            }

            public override string ToString()
            {
                return value;
            }

            public readonly static ProgressWidgetIterationStateDTO Completed = new("completed");

            public readonly static ProgressWidgetIterationStateDTO Executing = new("executing");

            public readonly static ProgressWidgetIterationStateDTO Scheduled = new("scheduled");
        }
    }
}
