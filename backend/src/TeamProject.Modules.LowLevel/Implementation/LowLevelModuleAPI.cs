using Npgsql;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.LowLevel.Contract;
using TeamProject.Platform.Settings;

namespace TeamProject.Modules.LowLevel.Implementation
{
    internal class LowLevelModuleAPI(IPostgresSettings postgresSettings) : ILowLevelModuleAPI
    {
        public async Task<bool> IsUserAnExternalCurator(UserGuid userId, CancellationToken cancellationToken = default)
        {
            using var connection = new NpgsqlConnection(postgresSettings.ConnectionString);
            await connection.OpenAsync(cancellationToken);

            using var command = connection.CreateCommand();

            command.CommandText = "SELECT count(*) FROM project WHERE external_curator_person_guid = @userId";
            command.Parameters.AddWithValue("@userId", userId.Value);

            var count = (long)(await command.ExecuteScalarAsync(cancellationToken))!;

            await connection.CloseAsync();

            return 0 < count;
        }

        public async Task<bool> IsUserAnInternalCurator(UserGuid userId, CancellationToken cancellationToken = default)
        {
            using var connection = new NpgsqlConnection(postgresSettings.ConnectionString);
            await connection.OpenAsync(cancellationToken);

            using var command = connection.CreateCommand();

            command.CommandText = "SELECT count(*) FROM pe_project WHERE curator_guid = @userId";
            command.Parameters.AddWithValue("@userId", userId.Value);

            var count = (long)(await command.ExecuteScalarAsync(cancellationToken))!;

            await connection.CloseAsync();

            return 0 < count;
        }

        public async Task<bool> IsUserAStudent(UserGuid userId, CancellationToken cancellationToken = default)
        {
            using var connection = new NpgsqlConnection(postgresSettings.ConnectionString);
            await connection.OpenAsync(cancellationToken);

            using var command = connection.CreateCommand();

            command.CommandText = "SELECT count(*) FROM pe_member WHERE user_guid = @userId";
            command.Parameters.AddWithValue("@userId", userId.Value);

            var count = (long)(await command.ExecuteScalarAsync(cancellationToken))!;

            await connection.CloseAsync();

            return 0 < count;
        }

        public async Task<bool> IsUserAnExpert(UserGuid userId, CancellationToken cancellationToken = default)
        {
            using var connection = new NpgsqlConnection(postgresSettings.ConnectionString);
            await connection.OpenAsync(cancellationToken);

            using var command = connection.CreateCommand();

            command.CommandText = "SELECT count(*) FROM project_instance_expert WHERE person_id = @userId";
            command.Parameters.AddWithValue("@userId", userId.Value);

            var count = (long)(await command.ExecuteScalarAsync(cancellationToken))!;

            await connection.CloseAsync();

            return 0 < count;
        }

        public async Task<bool> IsUserACustomer(UserGuid userId, CancellationToken cancellationToken = default)
        {
            using var connection = new NpgsqlConnection(postgresSettings.ConnectionString);
            await connection.OpenAsync(cancellationToken);

            using var command = connection.CreateCommand();

            command.CommandText = "SELECT count(*) FROM project WHERE customer_user_guid = @userId";
            command.Parameters.AddWithValue("@userId", userId.Value);

            var count = (long)(await command.ExecuteScalarAsync(cancellationToken))!;

            await connection.CloseAsync();

            return 0 < count;
        }

        public async Task<bool> IsUserAProgramHead(UserGuid userId, CancellationToken cancellationToken = default)
        {
            using var connection = new NpgsqlConnection(postgresSettings.ConnectionString);
            await connection.OpenAsync(cancellationToken);

            using var command1 = connection.CreateCommand();

            command1.CommandText = "SELECT count(*) FROM \"program\" WHERE manager_id = @userId";
            command1.Parameters.AddWithValue("@userId", userId.Value);

            if (0 < (long)(await command1.ExecuteScalarAsync(cancellationToken))!)
            {
                await connection.CloseAsync();
                return true;
            }

            using var command2 = connection.CreateCommand();

            command2.CommandText = "select count(*) from \"program\" where @userId = any (\"assistant_ids\");";
            command2.Parameters.AddWithValue("@userId", userId.Value);

            if (0 < (long)(await command2.ExecuteScalarAsync(cancellationToken))!)
            {
                await connection.CloseAsync();
                return true;
            }

            await connection.CloseAsync();
            return false;
        }

        public async Task<IDictionary<InstanceId, CurrentIterationDTO>> GetCurrentIterationsAsync(IEnumerable<InstanceId> instanceIds, CancellationToken cancellationToken = default)
        {
            var rows = new List<IterationRow>();

            if (!instanceIds.Any())
            {
                return new Dictionary<InstanceId, CurrentIterationDTO>();
            }

            using var connection = new NpgsqlConnection(postgresSettings.ConnectionString);
            await connection.OpenAsync(cancellationToken);

            using var command = connection.CreateCommand();

            var instanceIdsParameter = string.Join(',', instanceIds.Select(x => $"'{x.Value}'"));

            command.CommandText =
                "select i.id, i.instance_id, i.title, i.date_begin, i.date_end, count(t.id) task_count " +
                "from pe_iteration i " +
                "left join pe_task t on i.id = t.iteration_id " +
                $"where (not i.is_deleted) and (current_date between i.date_begin and i.date_end) and (i.instance_id in ({instanceIdsParameter})) " +
                "group by i.id, i.instance_id, i.title, i.date_begin, i.date_end";

            using var reader = await command.ExecuteReaderAsync(cancellationToken);

            while (reader.Read())
            {
                rows.Add(new IterationRow()
                {
                    Id = reader.GetInt32(0),
                    InstanceId = reader.GetGuid(1),
                    Title = reader.GetString(2),
                    DateBegin = reader.GetDateTime(3),
                    DateEnd = reader.GetDateTime(4),
                    TaskCount = reader.GetInt32(5),
                });
            }

            await reader.CloseAsync();
            await connection.CloseAsync();

            return rows
                .GroupBy(x => x.InstanceId)
                .ToDictionary(x => new InstanceId(x.Key), x => new CurrentIterationDTO(x.First().Title, DateOnly.FromDateTime(x.First().DateBegin), DateOnly.FromDateTime(x.First().DateEnd), x.First().TaskCount));
        }

        private record IterationRow
        {
            public int Id { get; init; }
            public Guid InstanceId { get; init; }
            public string Title { get; init; } = null!;
            public DateTime DateBegin { get; init; }
            public DateTime DateEnd { get; init; }
            public int TaskCount { get; init; }
        }
    }
}
