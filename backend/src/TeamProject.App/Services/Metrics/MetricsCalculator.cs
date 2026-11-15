using OpenTelemetry.Metrics;

namespace TeamProject.App.Services.Metrics
{
    public static class MetricsCalculator
    {
        public static MetricSnapshot? CalculateSnapshot(Metric durationMetric)
        {
            if (durationMetric.MetricType != MetricType.Histogram) return null;

            long totalGlobalCount = 0;
            double totalGlobalSum = 0;

            double[]? globalBounds = null;
            long[]? globalBucketCounts = null;

            // Агрегируем бакеты со всех MetricPoint (разные роуты, методы и статус-коды)
            foreach (ref readonly var metricPoint in durationMetric.GetMetricPoints())
            {
                long currentCount = metricPoint.GetHistogramCount();
                if (currentCount == 0) continue;

                totalGlobalCount += currentCount;
                totalGlobalSum += metricPoint.GetHistogramSum();

                var currentBuckets = metricPoint.GetHistogramBuckets();

                if (globalBucketCounts == null)
                {
                    int bucketSize = 0;
                    foreach (var _ in currentBuckets) bucketSize++;

                    globalBucketCounts = new long[bucketSize];
                    globalBounds = new double[bucketSize];

                    int idx = 0;
                    foreach (var b in currentBuckets)
                    {
                        globalBounds[idx] = b.ExplicitBound;
                        globalBucketCounts[idx] = b.BucketCount;
                        idx++;
                    }
                }
                else
                {
                    int idx = 0;
                    foreach (var b in currentBuckets)
                    {
                        if (idx < globalBucketCounts.Length)
                        {
                            globalBucketCounts[idx] += b.BucketCount;
                        }
                        idx++;
                    }
                }
            }

            if (totalGlobalCount == 0 || globalBucketCounts == null || globalBounds == null)
                return null;

            // Переводим среднее в миллисекунды (метрика http.server.request.duration по дефолту в секундах)
            double avgMs = (totalGlobalSum / totalGlobalCount) * 1000;

            // Считаем Мин, Макс и Перцентили
            var analysis = AnalyzeGlobalBuckets(globalBounds, globalBucketCounts, totalGlobalCount, avgMs);

            return new MetricSnapshot(
                DateTime.UtcNow,
                totalGlobalCount,
                analysis.Min,
                analysis.Max,
                avgMs,
                analysis.P90,
                analysis.P95
            );
        }

        private static HistogramAnalysisResult AnalyzeGlobalBuckets(double[] bounds, long[] bucketCounts, long totalCount, double avgMs)
        {
            if (totalCount == 1)
            {
                return new HistogramAnalysisResult(avgMs, avgMs, avgMs, avgMs);
            }

            double target90 = totalCount * 0.90;
            double target95 = totalCount * 0.95;

            long cumulativeCount = 0;
            double p90 = 0;
            double p95 = 0;

            double minMs = -1;
            double maxMs = 0;
            double previousBoundSec = 0;

            for (int i = 0; i < bucketCounts.Length; i++)
            {
                long countInBucket = bucketCounts[i];
                double currentBoundSec = bounds[i];

                if (countInBucket > 0)
                {
                    if (minMs == -1)
                    {
                        minMs = previousBoundSec * 1000;
                    }
                    if (currentBoundSec != double.PositiveInfinity)
                    {
                        maxMs = currentBoundSec * 1000;
                    }
                }

                cumulativeCount += countInBucket;

                if (p90 == 0 && cumulativeCount >= target90)
                {
                    p90 = currentBoundSec == double.PositiveInfinity
                        ? previousBoundSec * 1000
                        : ((previousBoundSec + currentBoundSec) / 2.0) * 1000;
                }

                if (p95 == 0 && cumulativeCount >= target95)
                {
                    p95 = currentBoundSec == double.PositiveInfinity
                        ? previousBoundSec * 1000
                        : ((previousBoundSec + currentBoundSec) / 2.0) * 1000;
                }

                if (currentBoundSec != double.PositiveInfinity)
                {
                    previousBoundSec = currentBoundSec;
                }
            }

            if (maxMs == 0) maxMs = previousBoundSec * 1000;
            if (minMs == -1) minMs = 0;
            if (p90 == 0) p90 = avgMs;
            if (p95 == 0) p95 = avgMs;

            if (minMs > avgMs) minMs = avgMs;
            if (maxMs < avgMs) maxMs = avgMs;

            return new HistogramAnalysisResult(minMs, maxMs, p90, p95);
        }

        private record HistogramAnalysisResult(double Min, double Max, double P90, double P95);
    }
}
