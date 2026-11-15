using Microsoft.AspNetCore.Mvc;
using Npgsql;
using TeamProject.Domain.ValueObjects.Organization;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.RawSQL
{
    public class GetCompletedProjectsForStudentEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/students/{studentId}/completed-projects", HandleAsync)
                .AllowAnonymous()
                .WithSummary("API получения данных о завершенных проектах для заданного студента")
                .WithTags("students")
                .Produces(StatusCodes.Status200OK, typeof(IEnumerable<GetCompletedProjectsForStudentResponseDTO>));
        }

        public class GetCompletedProjectsForStudentResponseDTO
        {
            public Guid ProjectInstanceId { get; init; }
            public string ProjectTitle { get; init; } = null!;
            public string Customer { get; init; } = null!;
            public List<string> Experts { get; init; } = null!;
            public short Score { get; init; }
            public bool IsInternal { get; init; }
            public string? DifficultyLevel { get; init; }
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] string studentId,
            NpgsqlConnection dbConnection,
            CancellationToken cancellationToken)
        {
            await dbConnection.OpenAsync(cancellationToken);

            var projects = await LoadProjectsAsync(studentId, dbConnection, cancellationToken);

            foreach (var item in projects)
            {
                item.Experts.AddRange(await LoadExpertsAsync(item.ProjectInstanceId, dbConnection, cancellationToken));
            }

            await dbConnection.CloseAsync();

            return Results.Ok(projects);
        }

        private static async Task<List<GetCompletedProjectsForStudentResponseDTO>> LoadProjectsAsync(string studentId, NpgsqlConnection dbConnection, CancellationToken cancellationToken)
        {
            var sqlQuery =
                "SELECT project_instance.id, coalesce(project_instance.project_title_for_site, project.title), project.customer_org_name, coalesce(pisr.retaked_score, pisr.final_score, 0), coalesce(project_instance.difficulty_level, main_tg.diff_lvl, null) " +
                "FROM pe_member AS student " +
                "INNER JOIN project_instance ON student.instance_id = project_instance.id " +
                "INNER JOIN project ON project_instance.project_id = project.id " +
                "INNER JOIN project_instance_student_result pisr ON pisr.instance_id = project_instance.id AND pisr.student_id = student.student_uuid " +
                "LEFT JOIN (" +
                    "SELECT project_id, \"level\" AS diff_lvl, row_number() over(PARTITION BY project_id ORDER BY id) as rn " +
                    "FROM project_program " +
                    "WHERE is_main " +
                ") AS main_tg ON main_tg.project_id = project.id AND main_tg.rn = 1 " +
                "WHERE student.student_uuid = @studentId AND NOT(student.deleted) AND project_instance.completed AND NOT(pisr.final_score IS NULL AND pisr.retaked_score IS NULL)";

            var dbCommand = dbConnection.CreateCommand();

            dbCommand.CommandText = sqlQuery;
            dbCommand.Parameters.AddWithValue("@studentId", studentId);

            using var reader = await dbCommand.ExecuteReaderAsync(cancellationToken);

            var items = new List<GetCompletedProjectsForStudentResponseDTO>();

            while (await reader.ReadAsync(cancellationToken))
            {
                var customer = reader.GetString(2);

                var item = new GetCompletedProjectsForStudentResponseDTO()
                {
                    ProjectInstanceId = reader.GetGuid(0),
                    ProjectTitle = reader.GetString(1),
                    Customer = customer,
                    IsInternal = customer == OrganizationName.URFU_NAME,
                    Score = reader.IsDBNull(3) ? (short)0 : reader.GetInt16(3),
                    DifficultyLevel = reader.IsDBNull(4) ? null : reader.GetString(4),
                    Experts = [],
                };

                items.Add(item);
            }

            await reader.CloseAsync();
            return items;
        }

        private static async Task<List<string>> LoadExpertsAsync(Guid instanceId, NpgsqlConnection dbConnection, CancellationToken cancellationToken)
        {
            var sqlQuery = "SELECT DISTINCT org_name FROM project_instance_expert WHERE instance_id = @instanceId";

            var dbCommand = new NpgsqlCommand(sqlQuery, dbConnection);

            dbCommand.Parameters.AddWithValue("@instanceId", instanceId);

            var items = new List<string>();

            using var reader = await dbCommand.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                items.Add(reader.GetString(0));
            }

            await reader.CloseAsync();

            return items;
        }
    }
}
