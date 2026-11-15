namespace TeamProject.App.Services.Metrics
{
    using OpenTelemetry.Metrics;

    public static class OtelPercentileCalculator
    {
        public static double CalculatePercentile(in MetricPoint point, double percentile)
        {
            long totalCount = point.GetHistogramCount();
            if (totalCount == 0) return 0;

            // Определяем целевой порядковый номер запроса (ранг) для искомого перцентиля
            double targetRank = percentile * totalCount;
            long accumulatedCount = 0;

            double lowerBound = 0;
            bool isFirstBucket = true;

            // В .NET SDK по HistogramBuckets можно пройтись только через foreach
            foreach (var bucket in point.GetHistogramBuckets())
            {
                long countInBucket = bucket.BucketCount;
                accumulatedCount += countInBucket;

                // Если мы накопили достаточно запросов, значит перцентиль попал в этот бакет
                if (accumulatedCount >= targetRank)
                {
                    double upperBound = bucket.ExplicitBound;

                    // Если это самый последний (открытый) бакет до бесконечности
                    if (double.IsPositiveInfinity(upperBound))
                    {
                        return lowerBound;
                    }

                    // Если это самый первый бакет, интерполируем от нуля до верхней границы
                    if (isFirstBucket)
                    {
                        double firstFraction = targetRank / countInBucket;
                        return upperBound * firstFraction;
                    }

                    // Стандартная линейная интерполяция внутри бакета для высокой точности
                    long previousAccumulated = accumulatedCount - countInBucket;
                    double fraction = (targetRank - previousAccumulated) / countInBucket;

                    return lowerBound + (fraction * (upperBound - lowerBound));
                }

                // Запоминаем верхнюю границу текущего бакета — она станет нижней для следующего
                lowerBound = bucket.ExplicitBound;
                isFirstBucket = false;
            }

            return lowerBound;
        }
    }
}
