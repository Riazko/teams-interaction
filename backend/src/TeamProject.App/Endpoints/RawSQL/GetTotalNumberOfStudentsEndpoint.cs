using Microsoft.AspNetCore.Mvc;
using Npgsql;
using TeamProject.Domain.ValueObjects.Organization;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.RawSQL
{
    public class GetTotalNumberOfStudentsEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/integrations/students/total", HandleAsync)
                .AllowAnonymous()
                .WithTags("integrations")
                .WithSummary("Получение общего количества студентов в проектах с внешним заказчиком")
                .Produces(StatusCodes.Status200OK, typeof(TotalNumberOfStudentsDTO));
        }

        private record TotalNumberOfStudentsDTO(int NumberOfStudents);

        private static async Task<IResult> HandleAsync(
            [FromQuery] int year,
            [FromQuery] int term,
            NpgsqlConnection dbConnection,
            CancellationToken cancellationToken)
        {
            var sqlQuery =
                "SELECT COUNT(DISTINCT student.student_uuid)::int " +
                "FROM pe_member AS student " +
                "INNER JOIN project_instance ON student.instance_id = project_instance.id " +
                "INNER JOIN project ON project_instance.project_id = project.id " +
                "INNER JOIN pe_project AS subgroup ON student.project_id = subgroup.id " +
                "WHERE (NOT student.deleted) AND (NOT subgroup.deleted) AND (project.customer_org_name <> @excludeOrgName) AND (project_instance.edu_year = @eduYear) AND (project_instance.edu_term = @eduTerm)";

            await dbConnection.OpenAsync(cancellationToken);

            var dbCommand = new NpgsqlCommand(sqlQuery, dbConnection);

            dbCommand.Parameters.AddWithValue("@eduYear", year);
            dbCommand.Parameters.AddWithValue("@eduTerm", term);
            dbCommand.Parameters.AddWithValue("@excludeOrgName", OrganizationName.URFU.ToString());

            var nos = await dbCommand.ExecuteScalarAsync(cancellationToken);

            return Results.Ok(new TotalNumberOfStudentsDTO((int)nos!));
        }
    }
}
