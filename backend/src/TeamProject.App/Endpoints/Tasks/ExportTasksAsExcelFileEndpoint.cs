using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using TeamProject.App.Repositories;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Task;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.Tasks
{
    internal class ExportTasksAsExcelFileEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/workspaces/{instanceId}/tasks/export", HandleAsync)
                .RequireAuthorization()
                .WithDescription("Получить задачи экземпляра проекта в формате XLSX")
                .WithTags("workspaces")
                .Produces(StatusCodes.Status200OK);
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] InstanceId instanceId,
            IAuthenticatedUser user,
            ICoreDbContext dbContext,
            ITaskRepository taskRepository,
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

            var tasks = await taskRepository.GetByIterationIdAsync(projectInstance.Iterations.Select(x => x.Id), cancellationToken);

            var participants = projectInstance.GetParticipants().Where(student => tasks.Select(task => task.ExecutorParticipantId).Distinct().Contains(student.Id));

            var reportData = await GetReportData(projectInstance.Iterations, tasks, participants, cancellationToken);

            var stream = GenerateXlsx(reportData);

            return Results.File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "tasks.xlsx");
        }

        private static async Task<List<ReportRowData>> GetReportData(IEnumerable<Iteration> iterations, IEnumerable<TaskEntity> tasks, IEnumerable<Participant> participants, CancellationToken cancellationToken = default)
        {
            var rows = new List<ReportRowData>();

            foreach (var iteration in iterations.OrderBy(x => x.Beginning))
            {
                var tasksInTheIteration = tasks
                    .Where(x => x.IterationId == iteration.Id)
                    .OrderBy(x => x.CreatedAt);

                foreach (var task in tasksInTheIteration)
                {
                    string? executorPersonName = null;

                    if (task.ExecutorParticipantId is not null)
                    {
                        var participant = participants.Single(x => x.Id == task.ExecutorParticipantId);

                        var user = await participant.GetPersonAsync(cancellationToken);

                        executorPersonName = user.FullName;
                    }

                    rows.Add(new ReportRowData()
                    {
                        IterationId = iteration.Id,
                        IterationTitle = iteration.Title,
                        TaskId = task.Id,
                        TaskTitle = task.Title,
                        TaskDeadline = task.Deadline,
                        ExecutorFullname = executorPersonName,
                        TaskStateTitle = GetTaskStateTitle(task.Status),
                    });
                }
            }

            return rows;
        }

        private static string GetTaskStateTitle(TaskState? taskState)
        {
            if (taskState is null)
            {
                return "Запланирована";
            }
            else if (taskState == TaskState.IN_PROGRESS)
            {
                return "В работе";
            }
            else if (taskState == TaskState.ON_CHECKING)
            {
                return "На проверке";
            }
            else if (taskState == TaskState.COMPLETED)
            {
                return "Выполнена";
            }
            else
            {
                throw new ArgumentException("Unknown task state");
            }
        }

        private static MemoryStream GenerateXlsx(IEnumerable<ReportRowData> rows)
        {
            var memoryStream = new MemoryStream();

            using var workbook = new XLWorkbook();

            var worksheet = workbook.Worksheets.Add("Участники");

            worksheet.Column(1).Width = 50;
            worksheet.Column(2).Width = 50;
            worksheet.Column(3).Width = 20;
            worksheet.Column(4).Width = 40;
            worksheet.Column(5).Width = 20;

            var rowCounter = 1;

            var headers = new string[]
            {
                "Название итерации", "Название задачи", "Срок выполнения", "Ответственный", "Статус задачи",
            };

            for (int i = 1; i <= headers.Length; i++)
            {
                worksheet.Cell(rowCounter, i).Value = headers[i - 1];
                worksheet.Cell(rowCounter, i).Style.Font.Bold = true;
            }

            rowCounter++;

            // TODO: объединять ячейки (группировка по итерациям)

            foreach (var row in rows)
            {
                worksheet.Cell(rowCounter, 1).Value = row.IterationTitle;
                worksheet.Cell(rowCounter, 2).Value = row.TaskTitle;
                worksheet.Cell(rowCounter, 3).Value = row.TaskDeadline.HasValue ? row.TaskDeadline.Value.ToString("dd.MM.yyyy") : string.Empty;
                worksheet.Cell(rowCounter, 4).Value = row.ExecutorFullname;
                worksheet.Cell(rowCounter, 5).Value = row.TaskStateTitle;

                rowCounter++;
            }

            workbook.SaveAs(memoryStream);

            memoryStream.Position = 0;

            return memoryStream;
        }

        private class ReportRowData
        {
            public IterationId IterationId { get; set; } = null!;
            public string IterationTitle { get; set; } = null!;
            public TaskId TaskId { get; set; } = null!;
            public string TaskTitle { get; set; } = null!;
            public DateOnly? TaskDeadline { get; set; }
            public string? ExecutorFullname { get; set; } = null!;
            public string TaskStateTitle { get; set; } = null!;
        }
    }
}
