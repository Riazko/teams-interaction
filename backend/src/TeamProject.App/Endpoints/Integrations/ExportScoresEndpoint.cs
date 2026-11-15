using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.Domain.ValueObjects.Period;
using TeamProject.Domain.ValueObjects.Student;
using TeamProject.Projects.Contract;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.Integrations
{
    public class ExportScoresEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/integrations/scores", HandleAsync)
                .AllowAnonymous()
                .WithTags("integrations")
                .Produces(StatusCodes.Status200OK, typeof(IEnumerable<ExportScoresResponse>));
        }

        private static async Task<IResult> HandleAsync(
            [FromQuery] EduYear year,
            [FromQuery(Name = "term")] string semester,
            [FromQuery(Name = "group")] StudentGroupId groupId,
            [FromQuery(Name = "student")] StudentId? studentId,
            TeamProjectDbContext dbContext,
            IProjectsModuleAPI projectsModule,
            CancellationToken cancellationToken)
        {
            var term = semester switch
            {
                "Осенний" => EduTerm.Autumn,
                "Весенний" => EduTerm.Spring,
                _ => throw new ArgumentException("Unknown semester"),
            };

            var eduPeriod = new EduPeriod(year, term);

            var rows = await dbContext.Participants
                .AsNoTracking()
                .Where(x => x.GroupId == groupId)
                .Where(x => studentId == null || x.StudentId == studentId)
                .Join(dbContext.ProjectInstances, joined => joined.InstanceId, instance => instance.Id, (joined, instance) => new
                {
                    joined.InstanceId,
                    joined.StudentId,
                    joined.GroupId,
                    joined.RunpId,
                    instance.EduYear,
                    instance.EduTerm,
                    instance.ProjectId,
                    instance.Completed,
                    instance.CompletedAt,
                    instance.ClosedWithoutDefence,
                })
                .Where(x => x.Completed)
                .Where(x => x.EduYear == eduPeriod.Year)
                .Where(x => x.EduTerm == eduPeriod.Term)
                .Join(dbContext.InstanceStudentResults, joined => new
                {
                    joined.InstanceId,
                    joined.StudentId,
                }, result => new
                {
                    result.InstanceId,
                    result.StudentId,
                }, (joined, result) => new
                {
                    joined.StudentId,
                    joined.GroupId,
                    joined.RunpId,
                    joined.CompletedAt,
                    result.FinalScore,
                    result.RetakedScore,
                    result.RetakeDate,
                    joined.ClosedWithoutDefence,
                })
                .ToArrayAsync(cancellationToken);

            var result = new List<ExportScoresResponse>();

            foreach (var row in rows)
            {
                result.Add(new ExportScoresResponse(row.StudentId, row.GroupId, row.RunpId, row.FinalScore, DateOnly.FromDateTime(row.CompletedAt ?? DateTime.Now), false, row.ClosedWithoutDefence));

                if (row.RetakedScore.HasValue)
                {
                    result.Add(new ExportScoresResponse(row.StudentId, row.GroupId, row.RunpId, row.RetakedScore.Value, DateOnly.FromDateTime(row.RetakeDate ?? DateTime.Now), true, row.ClosedWithoutDefence));
                }
            }

            return Results.Ok(result);
        }

        /// <summary>
        /// Экспортируемая в БРС оценка студента
        /// </summary>
        /// <remarks>
        /// Экспортируемая в БРС оценка студента
        /// </remarks>
        /// <param name="studentId">Идентификатор студента UNI</param>
        /// <param name="groupId">Идентификатор академической группы UNI</param>
        /// <param name="runpId">Идентификатор оценки БРС</param>
        /// <param name="score">Оценка</param>
        /// <param name="date">Дата оценки</param>
        /// <param name="isRetake">Признак пересдачи</param>
        private class ExportScoresResponse(StudentId studentId, StudentGroupId groupId, string? runpId, double? score, DateOnly date, bool isRetake, bool withoutDefence)
        {
            [JsonPropertyName("Id")]
            public int? Id { get; } = null;

            [JsonPropertyName("StudentUid")]
            public StudentId StudentId { get; } = studentId;

            [JsonPropertyName("StudentGroupUid")]
            public StudentGroupId GroupId { get; } = groupId;

            [JsonPropertyName("RunpUid")]
            public string? RunpId { get; } = runpId;

            [JsonPropertyName("MaxScore")]
            public int MaxScore { get; } = 100;

            [JsonPropertyName("Score")]
            public double? Score { get; } = score;

            [JsonPropertyName("ScorePercent")]
            public double? ScorePercent
            {
                get => Score;
            }

            [JsonPropertyName("TaskCount")]
            public int? TaskCount { get; } = null;

            [JsonPropertyName("RightTaskCount")]
            public int? RightTaskCount { get; } = null;

            [JsonPropertyName("StartDate")]
            public DateOnly StartDate { get; } = date;

            [JsonPropertyName("EndDate")]
            public DateOnly EndDate
            {
                get => StartDate;
            }

            [JsonPropertyName("IsRetake")]
            public bool IsRetake { get; } = isRetake;

            [JsonPropertyName("IsMinor")]
            public int IsMinor { get; } = 1;

            [JsonPropertyName("isProgress")]
            public int IsProgress { get; } = 0;

            /// <summary>
            /// Признак того, что студент не явился
            /// </summary>
            [JsonPropertyName("hasNotAttended")]
            public bool HasNotAttended { get; } = withoutDefence;
        }
    }
}
