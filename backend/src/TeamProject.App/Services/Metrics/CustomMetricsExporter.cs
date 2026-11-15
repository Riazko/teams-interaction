using OpenTelemetry;
using OpenTelemetry.Metrics;

namespace TeamProject.App.Services.Metrics
{
    public class CustomMetricsExporter(MetricsStore store, ILogger<CustomMetricsExporter> logger) : BaseExporter<Metric>
    {
        // Это единственный обязательный метод для переопределения в BaseExporter
        public override ExportResult Export(in Batch<Metric> batch)
        {
            foreach (var metric in batch)
            {
                if (metric.Name == "http.server.request.duration")
                {
                    // Вызываем наш статический вычислятор
                    var snapshot = MetricsCalculator.CalculateSnapshot(metric);

                    if (snapshot != null)
                    {
                        // Сохраняем результат в циклическую очередь
                        store.Add(snapshot);

                        // Пишем в лог ровно одну агрегированную строку
                        logger.LogInformation(
                            "HTTP Итог за минуту | Всего запросов: {Count} | Мин: {Min:F1}мс | Макс: {Max:F1}мс | Среднее: {Avg:F1}мс | P90: {P90:F1}мс | P95: {P95:F1}мс",
                            snapshot.TotalCount, snapshot.MinMs, snapshot.MaxMs, snapshot.AvgMs, snapshot.P90Ms, snapshot.P95Ms
                        );
                    }
                }
            }
            return ExportResult.Success;
        }
    }
}
