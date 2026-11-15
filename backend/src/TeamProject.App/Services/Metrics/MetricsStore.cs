using System.Collections.Concurrent;

namespace TeamProject.App.Services.Metrics
{
    public class MetricsStore
    {
        private const int MAX_ITEMS = 10;

        private readonly ConcurrentQueue<MetricSnapshot> _history = new();

        public void Add(MetricSnapshot snapshot)
        {
            _history.Enqueue(snapshot);

            while (_history.Count > MAX_ITEMS)
            {
                _history.TryDequeue(out _);
            }
        }

        public IReadOnlyCollection<MetricSnapshot> GetHistory() => [.. _history];
    }

}
