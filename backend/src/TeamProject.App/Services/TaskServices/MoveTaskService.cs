using TeamProject.App.Repositories;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Core.Domain.Entities;
using TeamProject.Core.Domain.Results;
using TeamProject.Domain.Shared.Messages;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Domain.ValueObjects.Task;

namespace TeamProject.App.Services.TaskServices
{
    public class MoveTaskService(
        ICoreDbContext dbContext,
        ITaskRepository taskRepository,
        ITaskStateChangeRepository taskStateChangeRepository)
    {
        // TODO: перенести проверки в экземпляр проекта
        public async Task<Result> MoveTaskAsync(IAuthenticatedUser user, TaskId taskId, IterationId? iterationId, TaskState? taskState, int position, CancellationToken cancellationToken)
        {
            var task = await taskRepository.GetByIdAsync(taskId, cancellationToken);

            if (task is null)
            {
                return Result.Failure("Задача не найдена");
            }

            var projectInstance = await dbContext.GetProjectInstanceByIterationIdAsync(task.IterationId, cancellationToken);

            if (projectInstance is null)
            {
                return Result.Failure("Экземпляр проекта не найден");
            }

            if (projectInstance.Completed || projectInstance.GradingClosed)
            {
                return Result.Failure(ErrorMessage.PROJECT_INSTANCE_COMPLETED);
            }

            var oldTaskState = task.Status;
            var newTaskState = taskState;

            if (iterationId is not null && task.IterationId != iterationId)
            {
                // перенос задачи в другую итерацию
                // TODO: проверить наличие права на перенос в столбец "новой" итерации
                if (user.IsAdmin || projectInstance.IsUserTheMainCurator(user.Guid))
                {
                    await taskRepository.MoveAsync(task, iterationId, newTaskState, cancellationToken);
                }
                else
                {
                    return Result.Failure("Доступ запрещен");
                }
            }
            else
            {
                // Перенос задачи внутри итерации

                if (oldTaskState == newTaskState)
                {
                    // Перенос задачи без изменения ее состояния

                    if (user.IsAdmin || projectInstance.IsUserAParticipant(user.Guid) || projectInstance.IsUserACurator(user.Guid))
                    {
                        await taskRepository.MoveAsync(task, position, cancellationToken);
                    }
                    else
                    {
                        return Result.Failure("Доступ запрещен");
                    }
                }
                else
                {
                    // Перенос задачи с изменением ее состояния

                    if (CanUserChangeTaskState(user, projectInstance, task, newTaskState))
                    {
                        await taskRepository.MoveAsync(task, newTaskState, position, cancellationToken);
                    }
                    else
                    {
                        return Result.Failure("Доступ запрещен");
                    }
                }
            }

            if (oldTaskState != newTaskState)
            {
                var taskStateChange = new TaskStateChangeEntity(task.Id, user.Guid, oldTaskState, newTaskState);
                await taskStateChangeRepository.CreateAsync(taskStateChange, cancellationToken);
            }

            return Result.Success();
        }

        /// <summary>
        /// Определить, может ли пользователь сменить состояние задачи
        /// </summary>
        private static bool CanUserChangeTaskState(IAuthenticatedUser user, ProjectInstance instance, TaskEntity task, TaskState? newTaskState)
        {
            if (task.Status == TaskState.COMPLETED && instance.IsUserAParticipant(user.Guid))
            {
                // https://task-dit.urfu.ru/issue/LKP_TeamProject-256
                // Студенты сейчас могут перенести задачу из колонки "Сделано" в любую другую колонку. Нужно запретить этот перенос для студентов
                return false;
            }

            if (newTaskState is null)
            {
                return CanUserMarkTaskAsPlanned(user, instance, task);
            }
            else if (newTaskState == TaskState.IN_PROGRESS)
            {
                return CanUserMarkTaskAsInProgress(user, instance, task);
            }
            else if (newTaskState == TaskState.ON_CHECKING)
            {
                return CanUserMarkTaskAsOnChecking(user, instance, task);
            }
            else if (newTaskState == TaskState.COMPLETED)
            {
                return CanUserMarkTaskAsCompleted(user, instance, task);
            }
            else
            {
                throw new ArgumentException("Unknown task state");
            }
        }

        /// <summary>
        /// Определить, может ли пользователь перемеcтить задачу в столбец "Запланировано"
        /// </summary>
        private static bool CanUserMarkTaskAsPlanned(IAuthenticatedUser user, ProjectInstance instance, TaskEntity task)
        {
            if (user.IsAdmin || instance.IsUserTheMainCurator(user.Guid) || instance.IsUserTheTeamLeader(user.Guid))
            {
                // могут админы, главные кураторы и руководители со стороны студентов
                return true;
            }

            if (task.ExecutorParticipantId is not null)
            {
                var executorParticipant = instance.GetParticipantById(task.ExecutorParticipantId);

                if (executorParticipant is not null)
                {
                    var thematicGroupId = instance.GetThematicGroupForParticipant(executorParticipant.Id);

                    if (thematicGroupId is not null)
                    {
                        // может куратор тематической группы, в которой числится исполнитель
                        return instance.IsUserTheCuratorOfTheThematicGroup(user.Guid, thematicGroupId);
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// Определить, может ли пользователь перемеcтить задачу в столбец "В работе"
        /// </summary>
        private static bool CanUserMarkTaskAsInProgress(IAuthenticatedUser user, ProjectInstance instance, TaskEntity task)
        {
            // такие же условия, как для перемещения в столбец "На проверке"
            return CanUserMarkTaskAsOnChecking(user, instance, task);
        }

        /// <summary>
        /// Определить, может ли пользователь перемеcтить задачу в столбец "На проверке"
        /// </summary>
        private static bool CanUserMarkTaskAsOnChecking(IAuthenticatedUser user, ProjectInstance instance, TaskEntity task)
        {
            if (user.IsAdmin || instance.IsUserTheMainCurator(user.Guid) || instance.IsUserTheTeamLeader(user.Guid))
            {
                // могут админы, главные кураторы и руководители со стороны студентов
                return true;
            }

            if (task.ExecutorParticipantId is not null)
            {
                var executorParticipant = instance.GetParticipantById(task.ExecutorParticipantId);

                if (executorParticipant is not null)
                {
                    if (user.Guid == executorParticipant.UserGuid)
                    {
                        // может сам исполнитель этой задачи
                        return true;
                    }

                    var thematicGroupId = instance.GetThematicGroupForParticipant(executorParticipant.Id);

                    if (thematicGroupId is not null)
                    {
                        // может куратор тематической группы, в которой числится исполнитель
                        return instance.IsUserTheCuratorOfTheThematicGroup(user.Guid, thematicGroupId);
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// Определить, может ли пользователь перемеcтить задачу в столбец "Выполнена"
        /// </summary>
        private static bool CanUserMarkTaskAsCompleted(IAuthenticatedUser user, ProjectInstance instance, TaskEntity task)
        {
            if (user.IsAdmin || instance.IsUserTheMainCurator(user.Guid))
            {
                // могут админы и главные кураторы
                return true;
            }

            if (task.ExecutorParticipantId is not null)
            {
                var executorParticipant = instance.GetParticipantById(task.ExecutorParticipantId);

                if (executorParticipant is not null)
                {
                    var thematicGroupId = instance.GetThematicGroupForParticipant(executorParticipant.Id);

                    if (thematicGroupId is not null)
                    {
                        // может куратор тематической группы, в которой числится исполнитель
                        return instance.IsUserTheCuratorOfTheThematicGroup(user.Guid, thematicGroupId);
                    }
                }
            }

            return false;
        }
    }
}
