using Microsoft.AspNetCore.Mvc;
using Npgsql;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.Core.Domain.Auth;
using TeamProject.Domain.ValueObjects.EduProgram;
using TeamProject.Infrastructure.Auth;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.RawSQL
{
    public class GetStudentResultsByEduProgramEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/export/student-results", HandleAsync)
                .RequireAuthorization(AuthorizationPolicyName.Integrations)
                .WithSummary("API получения данных с оценками студентов по ОП")
                .WithTags("export")
                .Produces(StatusCodes.Status200OK, typeof(IEnumerable<GetStudentResultsByEduProgramResponse>));
        }

        private record GetStudentResultsByEduProgramResponse
        {
            public int EduYear { get; init; }
            public int EduTerm { get; init; }
            public string StudentUuid { get; init; } = null!;
            public short Score { get; init; }
            public float ParticipationCoefficient { get; init; }
            public string ProjectName { get; init; } = null!;
            public string ProjectShortName { get; init; } = null!;
            public string ProjectDiplomaName { get; init; } = null!;
        }

        private static async Task<IResult> HandleAsync(
            [FromQuery(Name = "program_id")] ProgramUuid programUuid,
            [FromQuery(Name = "edu_year")] int eduYear,
            [FromQuery(Name = "edu_term")] int eduTerm,
            TeamProjectDbContext dbContext,
            ISystemUser user,
            NpgsqlConnection dbConnection,
            CancellationToken cancellationToken)
        {
            if (!user.Name.Equals("colibri"))
            {
                return Results.Forbid();
            }

            var result = new List<GetStudentResultsByEduProgramResponse>();

            var sqlQuery =
                "select pis.student_uuid, coalesce (pisr.retaked_score, pisr.final_score) as score, coalesce(pisr.coefficient, 0) as coef, p.title, pp.short_title, pp.title_for_diploma " +
                "from project_instance_student_result pisr " +
                "join pe_member pis on pisr.student_id = pis.student_uuid " +
                "join project_program pp on pis.tgroup_id = pp.id " +
                "join \"program\" ep on pp.program_id = ep.id " +
                "join project p on pp.project_id = p.id " +
                "where not pis.deleted and p.edu_year = @eduYear and p.edu_term = @eduTerm and ep.uuid = @programUuid";

            await dbConnection.OpenAsync(cancellationToken);

            using var dbCommand = dbConnection.CreateCommand();

            dbCommand.CommandText = sqlQuery;
            dbCommand.Parameters.AddWithValue("@programUuid", programUuid.Value);
            dbCommand.Parameters.AddWithValue("@eduYear", eduYear);
            dbCommand.Parameters.AddWithValue("@eduTerm", eduTerm);

            using var reader = await dbCommand.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                result.Add(new GetStudentResultsByEduProgramResponse()
                {
                    EduYear = eduYear,
                    EduTerm = eduTerm,
                    StudentUuid = reader.GetString(0),
                    Score = reader.GetInt16(1),
                    ParticipationCoefficient = reader.GetFloat(2),
                    ProjectName = reader.GetString(3),
                    ProjectShortName = reader.GetString(4),
                    ProjectDiplomaName = reader.GetString(5),
                });
            }

            await reader.CloseAsync();
            await dbConnection.CloseAsync();

            return Results.Ok(result);
        }
    }
}
