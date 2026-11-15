using Microsoft.Extensions.Logging;
using Npgsql;
using Polly;
using Polly.Retry;

namespace TeamProject.Infrastructure.Orleans.Storages.Postgres
{
    public static class PostgresPolicies
    {
        public static AsyncRetryPolicy CreateRetryPolicy(ILogger logger)
        {
            return Policy
                .Handle<PostgresException>(IsTransient)
                .WaitAndRetryAsync(
                    retryCount: 3,
                    sleepDurationProvider: attempt => TimeSpan.FromMilliseconds(50 * Math.Pow(2, attempt)),
                    onRetry: (ex, delay, attempt, _) =>
                    {
                        logger.LogWarning(ex, "Postgres retry {Attempt} after {Delay}ms", attempt, delay.TotalMilliseconds);
                    });
        }

        private static bool IsTransient(PostgresException ex)
        {
            return ex.SqlState switch
            {
                PostgresErrorCodes.SerializationFailure => true,
                PostgresErrorCodes.DeadlockDetected => true,
                PostgresErrorCodes.LockNotAvailable => true,
                PostgresErrorCodes.QueryCanceled => true,
                _ => false
            };
        }
    }
}
