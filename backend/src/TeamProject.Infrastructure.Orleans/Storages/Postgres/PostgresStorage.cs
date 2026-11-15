using Microsoft.Extensions.Logging;
using Npgsql;
using Orleans.Metadata;
using Orleans.Storage;
using Polly.Retry;
using System.Collections.Frozen;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;
using TeamProject.Infrastructure.Orleans.Storages.Postgres.Configurator;

namespace TeamProject.Infrastructure.Orleans.Storages.Postgres
{
    public class PostgresStorage(
        string storageName,
        GrainTypeResolver grainTypeResolver,
        IGrainScanner grainScanner,
        NpgsqlDataSource dataSource,
        ILogger<PostgresStorage> logger) : IGrainStorage, ILifecycleParticipant<ISiloLifecycle>
    {
        private readonly AsyncRetryPolicy retryPolicy = PostgresPolicies.CreateRetryPolicy(logger);

        /// <summary>
        /// Соответствие GrainType с C# типом ключа "зерна"
        /// </summary>
        private FrozenDictionary<GrainType, Type> primaryKeyTypes = FrozenDictionary<GrainType, Type>.Empty;

        /// <summary>
        /// Вспомогательный класс для кэширования сырого SQL
        /// </summary>
        private record StorageQueries(string CreateTableQuery, string SelectQuery, string UpsertQuery, string DeleteQuery);

        /// <summary>
        /// Кэш SQL-запросов для типа грейна и имени стейта
        /// </summary>
        private FrozenDictionary<(GrainType Type, string StateName), StorageQueries> queries = FrozenDictionary<(GrainType Type, string StateName), StorageQueries>.Empty;

        #region Реализация интерфейса ILifecycleParticipant<ISiloLifecycle>

        public void Participate(ISiloLifecycle lifecycle)
        {
            lifecycle.Subscribe(nameof(PostgresStorage), ServiceLifecycleStage.RuntimeInitialize, OnRuntimeInitialize);
        }

        private Task OnRuntimeInitialize(CancellationToken cancellationToken)
        {
            primaryKeyTypes = grainScanner.GetPrimaryKeyTypes(storageName).ToFrozenDictionary(x => grainTypeResolver.GetGrainType(x.Key), x => x.Value);

            var queries = new Dictionary<(GrainType GrainType, string StateName), StorageQueries>();

            foreach (var (grainType, stateNames) in grainScanner.GetStateNames(storageName).ToDictionary(x => grainTypeResolver.GetGrainType(x.Key), x => x.Value))
            {
                var primaryKeyDbType = primaryKeyDbTypes.GetValueOrDefault(primaryKeyTypes[grainType], "text");

                foreach (var stateName in stateNames)
                {
                    string tableName = grainType.GetDbTableName(stateName);

                    string createTableQuery =
                        $"CREATE TABLE IF NOT EXISTS {tableName} (\n" +
                        $"  id {primaryKeyDbType} PRIMARY KEY,\n" +
                        $"  payload jsonb not null,\n" +
                        $"  created_at timestamptz not null DEFAULT now(),\n" +
                        $"  updated_at timestamptz not null DEFAULT now(),\n" +
                        $"  version int8 not null\n" +
                        $");";

                    string selectQuery =
                        $"SELECT payload, version " +
                        $"FROM {tableName} " +
                        $"WHERE id = @id " +
                        $"FOR SHARE";

                    string upsertQuery =
                        $"INSERT INTO {tableName} (id, payload, version, created_at, updated_at) " +
                        $"VALUES (@id, @payload, 1, now(), now()) " +
                        $"ON CONFLICT (id) DO " +
                        $"UPDATE SET payload = EXCLUDED.payload, version = {tableName}.version + 1, updated_at = now() " +
                        $"WHERE {tableName}.version = @expectedVersion " +
                        $"RETURNING version";

                    string deleteQuery =
                        $"DELETE FROM {tableName} " +
                        $"WHERE id = @id AND version = @expectedVersion " +
                        $"RETURNING 1";

                    queries[(grainType, stateName)] = new StorageQueries(createTableQuery, selectQuery, upsertQuery, deleteQuery);
                }
            }

            this.queries = queries.ToFrozenDictionary();

            return Task.CompletedTask;
        }

        #endregion

        #region Реализация интерфейса IGrainStorage

        /// <inheritdoc/>
        public async Task ReadStateAsync<T>(string stateName, GrainId grainId, IGrainState<T> grainState)
        {
            var queries = GetQueries(grainId.Type, stateName);

            await retryPolicy.ExecuteAsync(async () =>
            {
                await using var conn = await dataSource.OpenConnectionAsync();
                await using var cmd = conn.CreateCommand();

                cmd.CommandText = queries.SelectQuery;

                cmd.Parameters.AddWithValue("id", GetPrimaryKeyValue(grainId));

                await using var reader = await cmd.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    var json = reader.GetString(0);
                    var version = reader.GetInt32(1);

                    grainState.State = JsonSerializer.Deserialize<T>(json, jsonSerializerOptions)!;
                    grainState.ETag = version.ToString();
                    grainState.RecordExists = true;
                }
                else
                {
                    grainState.RecordExists = false;
                }
            });
        }

        /// <inheritdoc/>
        public async Task WriteStateAsync<T>(string stateName, GrainId grainId, IGrainState<T> grainState)
        {
            var queries = GetQueries(grainId.Type, stateName);

            var expectedVersion = grainState.ETag is null ? 0 : int.Parse(grainState.ETag);

            await retryPolicy.ExecuteAsync(async () =>
            {
                await using var conn = await dataSource.OpenConnectionAsync();
                await using var cmd = conn.CreateCommand();

                cmd.CommandText = queries.UpsertQuery;

                cmd.Parameters.AddWithValue("id", GetPrimaryKeyValue(grainId));
                cmd.Parameters.AddWithValue("expectedVersion", expectedVersion);

                cmd.Parameters.Add("payload", NpgsqlTypes.NpgsqlDbType.Jsonb).Value = JsonSerializer.SerializeToUtf8Bytes(grainState.State, jsonSerializerOptions);

                var result = await cmd.ExecuteScalarAsync();

                if (result is not null && result is not DBNull)
                {
                    grainState.ETag = result.ToString();
                    grainState.RecordExists = true;
                }
                else
                {
                    throw new InconsistentStateException($"Version mismatch for grain {grainId}. Expected version: {grainState.ETag}");
                }
            });
        }

        /// <inheritdoc/>
        public async Task ClearStateAsync<T>(string stateName, GrainId grainId, IGrainState<T> grainState)
        {
            var queries = GetQueries(grainId.Type, stateName);

            var expectedVersion = grainState.ETag is null ? 0 : int.Parse(grainState.ETag);

            await retryPolicy.ExecuteAsync(async () =>
            {
                await using var conn = await dataSource.OpenConnectionAsync();
                await using var cmd = conn.CreateCommand();

                cmd.CommandText = queries.DeleteQuery;

                cmd.Parameters.AddWithValue("id", GetPrimaryKeyValue(grainId));
                cmd.Parameters.AddWithValue("expectedVersion", expectedVersion);

                var result = await cmd.ExecuteScalarAsync();

                if (result is not null && result is not DBNull)
                {
                    grainState.RecordExists = false;
                    grainState.ETag = null;
                }
                else
                {
                    throw new InconsistentStateException($"Version mismatch or record already deleted for grain {grainId}. Expected version: {grainState.ETag}");
                }
            });
        }

        #endregion

        /// <summary>
        /// Получить SQL запросы для создания таблиц хранения состояния "зерен" Orleans
        /// </summary>
        /// <returns></returns>
        public IEnumerable<string> GetCreateTableQueries()
        {
            return queries.Select(x => x.Value.CreateTableQuery);
        }

        /// <summary>
        /// Получить (создав при его отсутствии) набор SQL-запросов для заданного типа грейна и его стейта
        /// </summary>
        /// <param name="grainType"></param>
        /// <returns></returns>
        private StorageQueries GetQueries(GrainType grainType, string stateName)
        {
            if (queries.TryGetValue((grainType, stateName), out var foundQueries))
            {
                return foundQueries;
            }
            throw new ArgumentException("Unsupported grain type or its state name");
        }

        /// <summary>
        /// Получить типизированное значение первичного ключа таблицы БД
        /// </summary>
        private object GetPrimaryKeyValue(GrainId grainId)
        {
            if (primaryKeyTypes.TryGetValue(grainId.Type, out var expectedKeyType))
            {
                if (expectedKeyType == typeof(long) && grainId.TryGetIntegerKey(out long longKey, out _))
                {
                    return longKey;
                }

                if (expectedKeyType == typeof(Guid) && grainId.TryGetGuidKey(out Guid guidKey, out _))
                {
                    return guidKey;
                }
            }

            return grainId.Key.ToString();
        }

        private static readonly JsonSerializerOptions jsonSerializerOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
            WriteIndented = false,

            // Игнорировать свойства в JSON, которых больше нет в C# классе
            UnmappedMemberHandling = JsonUnmappedMemberHandling.Skip,

            // Игнорировать null-значения
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,

            // Разрешить чтение чисел в кавычках
            NumberHandling = JsonNumberHandling.AllowReadingFromString,

            // Не падать, если в JSON прилетели пустые строки вместо null
            // AllowTrailingCommas = true,

            // Для моих кастомных Grain States это не нужно.
            // А вот с системными грейнами, в частности с PubSub реализовать хранение не получилось. Ну и фиг с ним.
            // IncludeFields = true,
            // PropertyNameCaseInsensitive = true,
        };

        private static readonly Dictionary<Type, string> primaryKeyDbTypes = new()
        {
            [typeof(long)] = "int8",
            [typeof(Guid)] = "uuid",
        };
    }
}
