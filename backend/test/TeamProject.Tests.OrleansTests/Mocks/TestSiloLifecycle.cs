namespace TeamProject.Tests.ValueObjectTests.Mocks
{
    internal class TestSiloLifecycle : ISiloLifecycle
    {
        private readonly Dictionary<int, List<(string Name, Func<CancellationToken, Task> OnStart, Func<CancellationToken, Task> OnStop)>> subscribers = [];

        public int HighestCompletedStage => throw new NotImplementedException();

        public int LowestStoppedStage => throw new NotImplementedException();

        public IDisposable Subscribe(string name, int stage, ILifecycleObserver observer)
        {
            return Subscribe(name, stage, observer.OnStart, observer.OnStop);
        }

        public IDisposable Subscribe(string name, int stage, Func<CancellationToken, Task> onStart, Func<CancellationToken, Task> onStop)
        {
            if (!subscribers.TryGetValue(stage, out var list))
            {
                list = [];
                subscribers[stage] = list;
            }

            var record = (name, onStart, onStop);
            list.Add(record);

            // Возвращаем Dispose-токен для отписки (в тестах обычно не критично)
            return new DisposableAction(() => list.Remove(record));
        }

        /// <summary>
        /// Метод для ручного запуска конкретной стадии в тестах
        /// </summary>
        public async Task FireStageAsync(int stage, CancellationToken cancellationToken = default)
        {
            if (subscribers.TryGetValue(stage, out var actions))
            {
                foreach (var (Name, OnStart, OnStop) in actions.ToList())
                {
                    await OnStart(cancellationToken);
                }
            }
        }

        /// <summary>
        /// Метод для последовательного запуска цепочки стандартных стадий Orleans (от ранних к поздним)
        /// </summary>
        public async Task FireAllStagesUpToAsync(int maxStage, CancellationToken cancellationToken = default)
        {
            foreach (var stage in subscribers.Keys.Where(s => s <= maxStage).OrderBy(s => s))
            {
                await FireStageAsync(stage, cancellationToken);
            }
        }

        private class DisposableAction(Action action) : IDisposable
        {
            public void Dispose() => action();
        }
    }
}