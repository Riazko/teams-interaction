using Microsoft.EntityFrameworkCore;
using Npgsql;
using NpgsqlTypes;
using TeamProject.App.Infrastructure.DB.Constants;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.App.Repositories;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Domain.ValueObjects.Task;

namespace TeamProject.App.Infrastructure.DB.Repositories
{
    public class TaskRepository(TeamProjectDbContext dbContext) : ITaskRepository
    {
        public async Task<IEnumerable<TaskEntity>> GetByIterationIdAsync(IterationId iterationId, CancellationToken cancellationToken)
        {
            var entities = await dbContext.Tasks
                .Where(x => x.IterationId == iterationId)
                .ToArrayAsync(cancellationToken);

            return entities;
        }

        public async Task<IEnumerable<TaskEntity>> GetByIterationIdAsync(IEnumerable<IterationId> iterationIds, CancellationToken cancellationToken)
        {
            var entities = await dbContext.Tasks
                .Where(x => iterationIds.Contains(x.IterationId))
                .ToArrayAsync(cancellationToken);

            return entities;
        }

        public async Task<IEnumerable<TaskEntity>> GetByDeadlineDateAsync(DateOnly date, CancellationToken cancellationToken)
        {
            var entities = await dbContext.Tasks
                .Where(x => x.Deadline == date)
                .ToArrayAsync(cancellationToken);

            return entities;
        }

        public async Task<TaskEntity?> GetByIdAsync(TaskId id, CancellationToken cancellationToken)
        {
            var entity = await dbContext.Tasks
                .Where(x => x.Id == id)
                .SingleOrDefaultAsync(cancellationToken);

            return entity;
        }

        public async Task CreateAsync(TaskEntity entity, CancellationToken cancellationToken)
        {
            dbContext.Tasks.Add(entity);

            await dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateAsync(TaskEntity entity, CancellationToken cancellationToken)
        {
            dbContext.Entry(entity).State = EntityState.Modified;

            await dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(TaskEntity entity, CancellationToken cancellationToken)
        {
            dbContext.Entry(entity).Property(HiddenEntityField.IS_DELETED).CurrentValue = true;

            dbContext.Entry(entity).State = EntityState.Modified;

            await dbContext.SaveChangesAsync(cancellationToken);
        }

        #region constants

        /// <summary>
        /// Имя таблицы в БД, хранящей задачи
        /// </summary>
        private const string TABLE_TASK = "pe_task";

        /// <summary>
        /// Имя столбца в таблице БД, с идентификатором задачи
        /// </summary>
        private const string COLUMN_ID = "id";

        /// <summary>
        /// Имя столбца в таблице БД, с идентификатором итерации
        /// </summary>
        private const string COLUMN_ITERATION_ID = "iteration_id";

        /// <summary>
        /// Имя столбца в таблице БД, с позицией (индексом) задачи среди других задач в этом же состоянии
        /// </summary>
        private const string COLUMN_POSITION = "position";

        /// <summary>
        /// Имя столбца в таблице БД, с идентификатором состояния
        /// </summary>
        private const string COLUMN_TASK_STATE = "status";

        #endregion

        public async Task MoveAsync(TaskEntity entity, int newPosition, CancellationToken cancellationToken)
        {
            var oldPosition = entity.Position;

            using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                var sqlParameters = new NpgsqlParameter[]
                {
                    new("@task_id", entity.Id.Value),
                    new("@iteration_id", entity.IterationId.Value),
                    new("@task_state", NpgsqlDbType.Integer)
                    {
                        IsNullable = true,
                        Value = (entity.Status is not null) ? entity.Status.GetValue() : DBNull.Value,
                    },
                    new("@old_position", oldPosition),
                    new("@new_position", newPosition),
                };

                if (oldPosition < newPosition)
                {
                    // Наша задача передвигается ниже своего предыдущего места в столбце.
                    // Соответственно, передвигаем вверх задачи, которые находятся между старой и новой позициями нашей задачи
                    var sqlMoveUpOtherTasks =
                        $"UPDATE {TABLE_TASK} " +
                        $"SET {COLUMN_POSITION} = {COLUMN_POSITION} - 1 " +
                        $"WHERE ({COLUMN_ITERATION_ID} = @iteration_id) AND (COALESCE({COLUMN_TASK_STATE}, 0) = COALESCE(@task_state, 0)) AND (@old_position < {COLUMN_POSITION}) AND ({COLUMN_POSITION} <= @new_position)";

                    await dbContext.Database.ExecuteSqlRawAsync(sqlMoveUpOtherTasks, sqlParameters, cancellationToken);
                }
                else if (newPosition < oldPosition)
                {
                    // Наша задача передвигается выше своего предыдущего места в столбце.
                    // Соответственно, передвигаем вниз задачи, которые находятся между старой и новой позициями нашей задачи
                    var sqlMoveDownOtherTasks =
                        $"UPDATE {TABLE_TASK} " +
                        $"SET {COLUMN_POSITION} = {COLUMN_POSITION} + 1 " +
                        $"WHERE ({COLUMN_ITERATION_ID} = @iteration_id) AND (COALESCE({COLUMN_TASK_STATE}, 0) = COALESCE(@task_state, 0)) AND (@new_position <= {COLUMN_POSITION}) AND ({COLUMN_POSITION} < @old_position)";

                    await dbContext.Database.ExecuteSqlRawAsync(sqlMoveDownOtherTasks, sqlParameters, cancellationToken);
                }

                var sqlMoveTheTask =
                    $"UPDATE {TABLE_TASK} " +
                    $"SET {COLUMN_POSITION} = @new_position " +
                    $"WHERE {COLUMN_ID} = @task_id";

                await dbContext.Database.ExecuteSqlRawAsync(sqlMoveTheTask, sqlParameters, cancellationToken);

                await transaction.CommitAsync(cancellationToken);
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }

        public async Task MoveAsync(TaskEntity entity, TaskState? newTaskState, int newPosition, CancellationToken cancellationToken)
        {
            var oldTaskState = entity.Status;
            var oldPosition = entity.Position;

            using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                var sqlParameters = new NpgsqlParameter[]
                {
                    new("@task_id", entity.Id.Value),
                    new("@iteration_id", entity.IterationId.Value),
                    new("@old_task_state", NpgsqlDbType.Integer)
                    {
                        IsNullable = true,
                        Value = (oldTaskState is not null) ? oldTaskState.GetValue() : DBNull.Value,
                    },
                    new("@old_position", oldPosition),
                    new("@new_task_state", NpgsqlDbType.Integer)
                    {
                        IsNullable = true,
                        Value = (newTaskState is not null) ? newTaskState.GetValue() : DBNull.Value,
                    },

                    new("@new_position", newPosition),
                };

                // В столбце с новым статусом, освобождаем место под нашу задачу, сдвигая задачи, ниже места вставки, вниз на одну позицию
                var sqlMoveDownOtherTasks =
                    $"UPDATE {TABLE_TASK} " +
                    $"SET {COLUMN_POSITION} = {COLUMN_POSITION} + 1 " +
                    $"WHERE ({COLUMN_ITERATION_ID} = @iteration_id) AND (COALESCE({COLUMN_TASK_STATE}, 0) = COALESCE(@new_task_state, 0)) AND (@new_position <= {COLUMN_POSITION})";

                await dbContext.Database.ExecuteSqlRawAsync(sqlMoveDownOtherTasks, sqlParameters, cancellationToken);

                // Переносим нашу задачу в столбец с новым статусом
                var sqlMoveTheTask =
                    $"UPDATE {TABLE_TASK} " +
                    $"SET {COLUMN_TASK_STATE} = @new_task_state, {COLUMN_POSITION} = @new_position " +
                    $"WHERE {COLUMN_ID} = @task_id";

                await dbContext.Database.ExecuteSqlRawAsync(sqlMoveTheTask, sqlParameters, cancellationToken);

                // В столбце со старым статусом, сдвигаем на освободившееся место задачи, которые ранее находились ниже нашей задачи
                var sqlMoveUpOtherTasks =
                    $"UPDATE {TABLE_TASK} " +
                    $"SET {COLUMN_POSITION} = {COLUMN_POSITION} - 1 " +
                    $"WHERE ({COLUMN_ITERATION_ID} = @iteration_id) AND (COALESCE({COLUMN_TASK_STATE}, 0) = COALESCE(@old_task_state, 0)) AND (@old_position < {COLUMN_POSITION})";

                await dbContext.Database.ExecuteSqlRawAsync(sqlMoveUpOtherTasks, sqlParameters, cancellationToken);

                await transaction.CommitAsync(cancellationToken);
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }

        public async Task MoveAsync(TaskEntity entity, IterationId newIterationId, TaskState? newTaskState, CancellationToken cancellationToken)
        {
            int POSITION_ON_TOP = 0;

            using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                var sqlParameters = new NpgsqlParameter[]
                {
                    new("@task_id", entity.Id.Value),
                    new("@old_iteration_id", entity.IterationId.Value),
                    new("@new_iteration_id", newIterationId.Value),
                    new("@old_task_state", NpgsqlDbType.Integer)
                    {
                        IsNullable = true,
                        Value = (entity.Status is not null) ? entity.Status.GetValue() : DBNull.Value,
                    },
                    new("@new_task_state", NpgsqlDbType.Integer)
                    {
                        IsNullable = true,
                        Value = (newTaskState is not null) ? newTaskState.GetValue() : DBNull.Value,
                    },
                    new("@old_position", entity.Position),
                    new("@new_position", POSITION_ON_TOP),
                };

                // В столбце с новым статусом, освобождаем место под нашу задачу, сдвигая все задачи вниз на одну позицию
                var sqlMoveDownOtherTasks =
                    $"UPDATE {TABLE_TASK} " +
                    $"SET {COLUMN_POSITION} = {COLUMN_POSITION} + 1 " +
                    $"WHERE ({COLUMN_ITERATION_ID} = @new_iteration_id) AND (COALESCE({COLUMN_TASK_STATE}, 0) = COALESCE(@new_task_state, 0))";

                await dbContext.Database.ExecuteSqlRawAsync(sqlMoveDownOtherTasks, sqlParameters, cancellationToken);

                // Переносим нашу задачу в новую итерацию в столбец с новым статусом в самый верх (позиция = 0)
                var sqlMoveTheTask =
                    $"UPDATE {TABLE_TASK} " +
                    $"SET {COLUMN_ITERATION_ID} = @new_iteration_id, {COLUMN_TASK_STATE} = @new_task_state, {COLUMN_POSITION} = @new_position " +
                    $"WHERE {COLUMN_ID} = @task_id";

                await dbContext.Database.ExecuteSqlRawAsync(sqlMoveTheTask, sqlParameters, cancellationToken);

                // В столбце со старым статусом, сдвигаем на освободившееся место задачи, которые ранее находились ниже нашей задачи
                var sqlMoveUpOtherTasks =
                    $"UPDATE {TABLE_TASK} " +
                    $"SET {COLUMN_POSITION} = {COLUMN_POSITION} - 1 " +
                    $"WHERE ({COLUMN_ITERATION_ID} = @old_iteration_id) AND (COALESCE({COLUMN_TASK_STATE}, 0) = COALESCE(@old_task_state, 0)) AND (@old_position < {COLUMN_POSITION})";

                await dbContext.Database.ExecuteSqlRawAsync(sqlMoveUpOtherTasks, sqlParameters, cancellationToken);

                await transaction.CommitAsync(cancellationToken);
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }
    }
}
