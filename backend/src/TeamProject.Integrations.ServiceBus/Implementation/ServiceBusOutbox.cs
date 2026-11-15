using Npgsql;
using NpgsqlTypes;
using System.Threading.Channels;

namespace TeamProject.Integrations.ServiceBus.Implementation
{
    internal class ServiceBusOutbox(NpgsqlDataSource dataSource)
    {
        private readonly Channel<ServiceBusOutboxMessage> channel = Channel.CreateUnbounded<ServiceBusOutboxMessage>(new UnboundedChannelOptions
        {
            SingleReader = true, // Читать будет только один BackgroundService
            SingleWriter = false
        });

        public ChannelReader<ServiceBusOutboxMessage> Reader => channel.Reader;

        /// <summary>
        /// Запланировать отправку сообщения
        /// </summary>
        public async Task EnqueueAsync(ServiceBusOutgoingMessage message, CancellationToken cancellationToken = default)
        {
            var outboxMessage = new ServiceBusOutboxMessage(message);

            await SaveToDatabaseAsync(outboxMessage, cancellationToken);
            await channel.Writer.WriteAsync(outboxMessage, cancellationToken);
        }

        /// <summary>
        /// Подтвердить, что сообщение успешно отправлено
        /// </summary>
        public async Task AckAsync(Guid messageId, long packageId, CancellationToken cancellationToken = default)
        {
            await DeleteAsync(messageId, packageId, cancellationToken);
        }

        private async Task SaveToDatabaseAsync(ServiceBusOutboxMessage message, CancellationToken cancellationToken = default)
        {
            await using var conn = await dataSource.OpenConnectionAsync(cancellationToken);
            await using var cmd = conn.CreateCommand();

            cmd.CommandText = "INSERT INTO lk_connect_outbox (id, channel, entity, action, payload, created_at) VALUES (@id, @channel, @entity, @action, @payload, NOW())";

            cmd.Parameters.AddWithValue("id", message.Id);
            cmd.Parameters.AddWithValue("channel", message.Channel);
            cmd.Parameters.AddWithValue("entity", message.Entity);
            cmd.Parameters.AddWithValue("action", message.Action);
            cmd.Parameters.Add(new NpgsqlParameter("payload", NpgsqlDbType.Jsonb)
            {
                Value = message.Payload,
            });

            await cmd.ExecuteNonQueryAsync(cancellationToken);
        }

        private async Task DeleteAsync(Guid id, long packageId, CancellationToken cancellationToken = default)
        {
            await using var conn = await dataSource.OpenConnectionAsync(cancellationToken);
            await using var cmd = conn.CreateCommand();

            cmd.CommandText = "UPDATE lk_connect_outbox SET sent = true, sent_at = NOW(), package_id = @package_id WHERE id = @id";

            cmd.Parameters.AddWithValue("id", id);
            cmd.Parameters.AddWithValue("package_id", packageId);

            await cmd.ExecuteNonQueryAsync(cancellationToken);
        }

        //private async Task DeleteAsync(long id, CancellationToken cancellationToken = default)
        //{
        //    await using var conn = await dataSource.OpenConnectionAsync(cancellationToken);
        //    await using var cmd = conn.CreateCommand();

        //    cmd.CommandText = "DELETE FROM lk_connect_outbox WHERE id = @id";

        //    cmd.Parameters.AddWithValue("id", id);

        //    await cmd.ExecuteNonQueryAsync(cancellationToken);
        //}

        public async Task InitializeAsync(CancellationToken cancellationToken = default)
        {
            await using var conn = await dataSource.OpenConnectionAsync(cancellationToken);
            await using var cmd = conn.CreateCommand();

            cmd.CommandText = "SELECT id, channel, entity, action, payload FROM lk_connect_outbox WHERE sent = false ORDER BY created_at ASC";

            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                var message = new ServiceBusOutboxMessage(
                    reader.GetGuid(0),
                    reader.GetString(1),
                    reader.GetString(2),
                    reader.GetString(3),
                    reader.GetString(4)
                );

                await channel.Writer.WriteAsync(message, cancellationToken);
            }
        }
    }
}
