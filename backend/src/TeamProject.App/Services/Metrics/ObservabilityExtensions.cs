using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;

namespace TeamProject.App.Services.Metrics
{
    public static class ObservabilityExtensions
    {
        public static IServiceCollection ConfigureObservability(this IServiceCollection services, string? exporterUrl)
        {
            services
                .AddSingleton<MetricsStore>();

            services
                .AddOpenTelemetry()
                .ConfigureResource(resource =>
                {
                    resource.AddService("TeamProject");
                })
                .WithMetrics(metrics =>
                {
                    metrics.AddAspNetCoreInstrumentation();
                    metrics.AddRuntimeInstrumentation();
                    metrics.AddSqlClientInstrumentation();
                    metrics.AddMeter("Npgsql");
                    //metrics.AddEntityFrameworkCoreInstrumentation()
                    //metrics.AddConsoleExporter() - не включать на серверах! только для локальной отладки

                    if (!string.IsNullOrWhiteSpace(exporterUrl))
                    {
                        metrics.AddOtlpExporter(exporter =>
                        {
                            // Указываем адрес коллектора явно
                            exporter.Endpoint = new Uri(exporterUrl);

                            // Опционально: можно выбрать протокол HTTP/Protobuf вместо gRPC
                            // exporter.Protocol = OtlpExportProtocol.HttpProtobuf; // потребует порт 4318
                        });
                    }

                    metrics.AddReader(sp =>
                    {
                        var store = sp.GetRequiredService<MetricsStore>();
                        var logger = sp.GetRequiredService<ILogger<CustomMetricsExporter>>();

                        // Инициализируем наш кастомный экспортер
                        var exporter = new CustomMetricsExporter(store, logger);

                        return new PeriodicExportingMetricReader(exporter, 10000)
                        {
                            // КРИТИЧЕСКИ ВАЖНО: Дельта-режим сбрасывает метрики каждую минуту в 0, чтобы мы видели изолированные данные за период, а не нарастающий итог.
                            TemporalityPreference = MetricReaderTemporalityPreference.Delta
                        };
                    });

                    metrics.AddView("http.server.request.duration", new ExplicitBucketHistogramConfiguration
                    {
                        // Задаем детальную сетку бакетов в секундах:
                        // 5мс, 10мс, 25мс, 50мс, 75мс, 100мс, 150мс, 200мс, 250мс, 300мс, 400мс, 500мс, 750мс, 1с, 2.5с, 5с
                        Boundaries =
                        [
                            0.005, 0.010, 0.025, 0.050, 0.075, 0.100, 0.150, 0.200,
                            0.250, 0.300, 0.400, 0.500, 0.750, 1.000, 2.500, 5.000
                        ]
                    });
                });

            return services;
        }
    }
}
