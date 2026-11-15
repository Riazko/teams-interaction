using OpenTelemetry.Metrics;
using System.Collections;
using System.Collections.Concurrent;

namespace TeamProject.App.Services.Metrics
{
    public sealed class ThreadSafeMetricCollection : ICollection<Metric>
    {
        private readonly ConcurrentQueue<Metric> _queue = new();

        public void Add(Metric item) => _queue.Enqueue(item);

        public void Clear() => _queue.Clear();

        public IReadOnlyList<Metric> Snapshot() => [.. _queue];

        public IReadOnlyList<Metric> DrainSnapshot()
        {
            var result = new List<Metric>();
            while (_queue.TryDequeue(out var item))
            {
                result.Add(item);
            }
            return result;
        }

        public int Count => _queue.Count;

        public bool IsReadOnly => false;

        public bool Contains(Metric item) => _queue.Contains(item);

        public void CopyTo(Metric[] array, int arrayIndex) => _queue.CopyTo(array, arrayIndex);

        public bool Remove(Metric item) => throw new NotSupportedException("Удаление произвольного элемента не поддерживается для очереди метрик.");

        public IEnumerator<Metric> GetEnumerator() => _queue.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
