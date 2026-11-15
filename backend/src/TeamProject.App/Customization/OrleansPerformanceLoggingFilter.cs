
using System.Diagnostics;

namespace TeamProject.App.Customization
{
    public class OrleansPerformanceLoggingFilter(ILogger<OrleansPerformanceLoggingFilter> logger) : IIncomingGrainCallFilter
    {
        public async Task Invoke(IIncomingGrainCallContext context)
        {
            // Получаем тип гранулы
            var grainType = context.Grain?.GetType();
            var grainNamespace = grainType?.Namespace ?? string.Empty;

            // ИГНОРИРУЕМ СИСТЕМНЫЕ ВЫЗОВЫ ORLEANS
            // Это уберет шум от PersistentStreamPullingAgent, системных рендеров и менеджмента
            if (grainNamespace.StartsWith("Orleans.") || grainNamespace.StartsWith("Microsoft.Orleans."))
            {
                await context.Invoke();
                return;
            }

            // Засекаем время старта
            var stopwatch = Stopwatch.StartNew();

            try
            {
                // Передаем управление самой грануле
                await context.Invoke();
            }
            finally
            {
                stopwatch.Stop();
                var elapsedMs = stopwatch.ElapsedMilliseconds;

                // Если вызов гранулы занял больше допустимого лимита
                if (20 < elapsedMs)
                {
                    // Получаем метаданные вызова без рефлексии
                    var methodName = context.ImplementationMethod?.Name ?? "UnknownMethod";
                    var grainId = context.TargetId.ToString();

                    logger.LogWarning("[SLOW GRAIN CALL] {GrainType}({GrainId}).{MethodName} занял {ElapsedMs} ms!", grainType?.Name, grainId, methodName, elapsedMs);
                }
            }
        }
    }
}
