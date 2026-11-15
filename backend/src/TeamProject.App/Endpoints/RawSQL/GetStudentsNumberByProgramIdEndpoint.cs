using Microsoft.AspNetCore.Mvc;
using Npgsql;
using System.Data;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.RawSQL
{
    public class GetStudentsNumberByProgramIdEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/export/students-count/grouped-by-customer-org", HandleAsync)
                .AllowAnonymous()
                .WithTags("export")
                .Produces(StatusCodes.Status200OK, typeof(IEnumerable<OrgIdAndStudentsNumberDTO>));
        }

        private record OrgIdAndStudentsNumberDTO
        {
            public Guid OrgId { get; init; }
            public long StudentsCount { get; init; }
        }

        private static async Task<IResult> HandleAsync(
            [FromQuery(Name = "program_id")] int programId,
            [FromQuery(Name = "edu_year")] int? year,
            [FromQuery(Name = "edu_term")] int? term,
            NpgsqlConnection dbConnection,
            CancellationToken cancellationToken)
        {
            var result = new List<OrgIdAndStudentsNumberDTO>();

            var whereParts = new List<string>()
                {
                    "not m.deleted",
                    "not sg.deleted",
                    "pp.program_id = @programId",
                };

            if (year.HasValue)
            {
                whereParts.Add("p.edu_year = @eduYear");

                if (term.HasValue)
                {
                    whereParts.Add("p.edu_term = @eduTerm");
                }
            }

            var where = string.Join(" and ", whereParts.Select(x => $"({x})"));

            var sqlQuery =
                @$"select p.customer_org_id as OrgId, count(distinct m.student_uuid) as StudentsCount
                    from pe_member m
                    join pe_project sg on m.project_id = sg.id
                    join project_program pp on sg.id_program_lkp = pp.id 
                    join project p on pp.project_id = p.id 
                    where {where}
                    group by p.customer_org_id"
            ;

            await dbConnection.OpenAsync(cancellationToken);

            using var dbCommand = dbConnection.CreateCommand();

            dbCommand.CommandText = sqlQuery;
            dbCommand.Parameters.AddWithValue("@programId", programId);

            if (year.HasValue)
            {
                dbCommand.Parameters.AddWithValue("@eduYear", year.Value);

                if (term.HasValue)
                {
                    dbCommand.Parameters.AddWithValue("@eduTerm", term.Value);
                }
            }

            using var reader = await dbCommand.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                result.Add(new OrgIdAndStudentsNumberDTO()
                {
                    OrgId = reader.GetGuid(0),
                    StudentsCount = reader.GetInt64(1),
                });
            }

            await reader.CloseAsync();
            await dbConnection.CloseAsync();

            return Results.Ok(result);
        }
    }
}
