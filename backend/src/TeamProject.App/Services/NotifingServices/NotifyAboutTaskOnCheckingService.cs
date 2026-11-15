using Microsoft.EntityFrameworkCore;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.App.Repositories;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Notification;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Task;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Periods.Contract;

namespace TeamProject.App.Services.NotifingServices
{
    public class NotifyAboutTaskOnCheckingService(
        TeamProjectDbContext dbContext,
        IGrainFactory grainFactory,
        INotificationRepository notificationRepository)
    {
        // TODO: Переписать на чистом SQL
        public async Task NotifyAboutTaskOnCheckingAsync(CancellationToken cancellationToken)
        {
            var periodsGrain = grainFactory.GetGrain<IPeriodsGrain>(Guid.Empty);

            var currentPeriod = await periodsGrain.GetCurrentPeriodAsync(cancellationToken);

            var activeProjectInstances = dbContext.ProjectInstances
                .Where(x => !x.Completed)
                .Where(x => x.EduYear == currentPeriod.Year)
                .Where(x => x.EduTerm == currentPeriod.Term);

            var instancesTasks = await dbContext.Tasks
                .Where(x => x.Status == TaskState.ON_CHECKING)
                .Join(dbContext.Iterations, task => task.IterationId, iteration => iteration.Id, (task, iteration) => new
                {
                    Iteration = iteration,
                    Task = task,
                })
                .Join(activeProjectInstances, joined => joined.Iteration.InstanceId, instance => instance.Id, (joined, instance) => new
                {
                    InstanceId = instance.Id,
                    joined.Task,
                })
                .GroupBy(x => x.InstanceId, x => x.Task)
                .ToDictionaryAsync(x => x.Key, x => x.ToArray().AsEnumerable(), cancellationToken);

            var curators = new Dictionary<UserGuid, List<InstanceId>>();

            foreach (var instanceTasks in instancesTasks)
            {
                var instanceId = instanceTasks.Key;
                var instanceTasksOnChecking = instanceTasks.Value;

                try
                {
                    var projectInstance = await dbContext.GetProjectInstanceByIdAsync(instanceId, cancellationToken);

                    if (projectInstance is null)
                    {
                        continue;
                    }

                    foreach (var task in instanceTasksOnChecking)
                    {
                        var executor = projectInstance.GetParticipants().SingleOrDefault(x => x.Id == task.ExecutorParticipantId);

                        if (executor is null)
                        {
                            continue;
                        }

                        var curatorUserId = projectInstance.GetCuratorOfStudent(executor.StudentId);

                        if (curatorUserId is null)
                        {
                            continue;
                        }

                        if (curators.ContainsKey(curatorUserId))
                        {
                            if (!curators[curatorUserId].Contains(projectInstance.Id))
                            {
                                curators[curatorUserId].Add(projectInstance.Id);
                            }
                        }
                        else
                        {
                            curators.Add(curatorUserId,
                            [
                                projectInstance.Id,
                            ]);
                        }
                    }
                }
                catch
                {
                    // TODO: логировать
                }
            }

            var msg = "Вам на проверку выложены задачи";

            foreach (var curator in curators)
            {
                foreach (var instanceId in curator.Value)
                {
                    var notification = new Notification(curator.Key, instanceId, NotificationType.NOTIFICATION_FOR_CURATOR_THAT_NEW_TASKS_ARE_PENDING_CHECKING, msg);

                    await notificationRepository.AddAsync(notification, cancellationToken);
                }
            }
        }
    }
}
