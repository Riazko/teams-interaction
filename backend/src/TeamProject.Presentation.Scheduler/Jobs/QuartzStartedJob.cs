using Microsoft.Extensions.Logging;
using Quartz;

namespace TeamProject.Presentation.Scheduler.Jobs
{
    /// <summary>
    /// Тестовая задача, выполняется сразу после запуска Quartz
    /// </summary>
    [DisallowConcurrentExecution]
    internal class QuartzStartedJob(ILogger<QuartzStartedJob> logger) : IJob
    {
        public Task Execute(IJobExecutionContext context)
        {
            logger.LogInformation("Выполнена тестовая задача {taskName} - значит Quartz работает правильно", nameof(QuartzStartedJob));

            return Task.CompletedTask;
        }
    }
}
