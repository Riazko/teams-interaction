using Microsoft.EntityFrameworkCore;
using Npgsql;
using TeamProject.Domain.ValueObjects.EduProgram;
using TeamProject.Showcase.Data;

namespace TeamProject.Showcase.Services
{
    internal class GetProgramsService(ShowcaseDbContext dbContext)
    {
        public record GetProgramsResponse(ProgramId Id, string Title);

        private record EduProgramRow(int Id, string Title);

        public async Task<IEnumerable<GetProgramsResponse>> GetProgramsAsync(CancellationToken cancellationToken = default)
        {
            var eduPrograms = new List<EduProgramRow>();

            var connectionString = dbContext.Database.GetConnectionString();

            using var connection = new NpgsqlConnection(connectionString);

            await connection.OpenAsync(cancellationToken);

            var sql =
                "select distinct x.id, x.title " +
                "from showcase " +
                "cross join lateral jsonb_to_recordset(showcase.programs_json) as x(id int, title text) " +
                "where status = @status and programs_json is not null " +
                "order by x.title";

            using var command = connection.CreateCommand();

            command.CommandText = sql;
            command.Parameters.AddWithValue("@status", "published");

            using var reader = await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                eduPrograms.Add(new EduProgramRow(reader.GetInt32(0), reader.GetString(1)));
            }

            await reader.CloseAsync();
            await connection.CloseAsync();

            return eduPrograms.Select(x => new GetProgramsResponse(new ProgramId(x.Id), x.Title));
        }
    }
}
