using TeamProject.Presentation.Scheduler;

namespace TeamProject.App.Customization
{
    /// <summary>
    /// Запуск и остановка планировщика задач в зависимости от состояния Orleans Silo
    /// </summary>
    /// <param name="schedulerService"></param>
    public class SchedulerSiloLifecycleParticipant(ISchedulerService schedulerService) : ILifecycleParticipant<ISiloLifecycle>
    {
        public void Participate(ISiloLifecycle lifecycle)
        {
            lifecycle.Subscribe(
                observerName: nameof(SchedulerSiloLifecycleParticipant),
                stage: ServiceLifecycleStage.Active,
                onStart: OnSiloStartAsync,
                onStop: OnSiloStopAsync);
        }

        private async Task OnSiloStartAsync(CancellationToken cancellationToken)
        {
            await schedulerService.StartAsync(cancellationToken);
        }

        private async Task OnSiloStopAsync(CancellationToken cancellationToken)
        {
            await schedulerService.StopAsync(cancellationToken);
        }
    }
}
