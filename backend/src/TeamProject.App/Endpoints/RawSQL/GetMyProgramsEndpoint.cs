using Npgsql;
using TeamProject.Core.Domain.Auth;
using TeamProject.Domain.ValueObjects.EduProgram;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.RawSQL
{
    public class GetMyProgramsEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/programs/my", HandleAsync)
                .RequireAuthorization()
                .WithTags("programs")
                .WithSummary("Получение образовательных программ пользователя-РОПа")
                .Produces(StatusCodes.Status200OK);
        }

        private static async Task<IResult> HandleAsync(
            NpgsqlConnection dbConnection,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            var ids = new List<ProgramId>();

            await dbConnection.OpenAsync(cancellationToken);

            using var command = dbConnection.CreateCommand();

            command.CommandText = "SELECT id FROM \"program\" WHERE (\"manager_id\" = @userId) OR (@userId = any (\"assistant_ids\"))";
            command.Parameters.AddWithValue("@userId", user.Guid.Value);

            using var reader = await command.ExecuteReaderAsync(cancellationToken);

            while (reader.Read())
            {
                ids.Add(new ProgramId(reader.GetInt32(0)));
            }

            await reader.CloseAsync();
            await dbConnection.CloseAsync();

            return Results.Ok(ids);
        }
    }
}
