namespace TeamProject.App.Services.Metrics
{
    public record MetricSnapshot(DateTime Timestamp, long TotalCount, double MinMs, double MaxMs, double AvgMs, double P90Ms, double P95Ms);
}
