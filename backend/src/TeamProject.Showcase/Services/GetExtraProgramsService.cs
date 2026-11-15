using Microsoft.EntityFrameworkCore;
using Npgsql;
using TeamProject.Domain.ValueObjects.Showcase;
using TeamProject.Showcase.Contract.Models;
using TeamProject.Showcase.Data;

namespace TeamProject.Showcase.Services
{
    internal class GetExtraProgramsService(ShowcaseDbContext dbContext)
    {
        public async Task<IEnumerable<ShowcaseSite.ExtraProgramDTO>> GetExtraProgramsAsync(CancellationToken cancellationToken = default)
        {
            var eduPrograms = new List<ShowcaseSite.ExtraProgramDTO>();

            using var connection = new NpgsqlConnection(dbContext.Database.GetConnectionString());

            await connection.OpenAsync(cancellationToken);

            var sql =
                "select distinct x.id, x.code, x.name " +
                "from showcase " +
                "cross join lateral jsonb_to_record(showcase.extra_program) as x(id int, code text, name text) " +
                "where (showcases & @showcase = @showcase) and (status = @status) and (extra_program is not null) " +
                "order by x.name";

            using var command = connection.CreateCommand();

            command.CommandText = sql;
            command.Parameters.AddWithValue("@showcase", (int)ShowcaseType.DigitalChairShowcase);
            command.Parameters.AddWithValue("@status", "published");

            using var reader = await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                eduPrograms.Add(new ShowcaseSite.ExtraProgramDTO(reader.GetInt32(0), reader.GetString(1), reader.GetString(2)));
            }

            await reader.CloseAsync();
            await connection.CloseAsync();

            return eduPrograms;
        }
    }
}
