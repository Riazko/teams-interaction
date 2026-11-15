using Npgsql;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.RawSQL
{
    public class GetEduProgramsEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/programs", HandleAsync)
                .AllowAnonymous()
                .WithSummary("API получения списка образовательных программ")
                .WithTags("programs")
                .Produces(StatusCodes.Status200OK, typeof(IEnumerable<GetEduProgramsResponseDTO>));
        }

        private record GetEduProgramsResponseDTO(int Id, string Code, string Title);

        private static async Task<IResult> HandleAsync(
            NpgsqlConnection dbConnection,
            CancellationToken cancellationToken
            )
        {
            var sqlQuery =
                "SELECT DISTINCT p.id, p.code, p.title " +
                "FROM \"program\" as p " +
                "INNER JOIN project_program ON p.id = project_program.program_id " +
                "ORDER BY p.code";

            await dbConnection.OpenAsync(cancellationToken);

            var dbCommand = dbConnection.CreateCommand();

            dbCommand.CommandText = sqlQuery;

            using var reader = await dbCommand.ExecuteReaderAsync(cancellationToken);

            var response = new List<GetEduProgramsResponseDTO>();

            while (await reader.ReadAsync(cancellationToken))
            {
                response.Add(new GetEduProgramsResponseDTO(reader.GetInt32(0), reader.GetString(1), reader.GetString(2)));
            }

            await reader.CloseAsync();
            await dbConnection.CloseAsync();

            return Results.Ok(response);
        }
    }
}
