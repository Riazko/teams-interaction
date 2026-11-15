using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Orleans.Storage;
using TeamProject.Domain.ValueObjects.Period;
using TeamProject.Modules.Periods.Storage.Data;
using TeamProject.Modules.Periods.Storage.Data.Entities;

namespace TeamProject.Modules.Periods.Storage
{
    internal class PeriodsGrainStorage(IServiceProvider serviceProvider) : IGrainStorage
    {
        public async Task ReadStateAsync<T>(string stateName, GrainId grainId, IGrainState<T> grainState)
        {
            if (grainState is IGrainState<PeriodsState> periodsState)
            {
                using var scope = serviceProvider.CreateScope();

                var dbContext = scope.ServiceProvider.GetRequiredService<PeriodsDbContext>();

                var periods = await dbContext.Periods
                    .AsNoTracking()
                    .OrderBy(x => x.EduYear)
                    .ThenBy(x => x.EduTerm)
                    .ToListAsync();

                var currentPeriod = periods
                    .Where(x => x.IsCurrent)
                    .SingleOrDefault();

                periodsState.State = new PeriodsState()
                {
                    Available = [.. periods.Select(x => new PeriodsState.EduPeriodItem(x.EduYear.GetValue(), x.EduTerm.GetValue()))],
                    Current = currentPeriod is not null ? new PeriodsState.EduPeriodItem(currentPeriod.EduYear.GetValue(), currentPeriod.EduTerm.GetValue()) : null,
                };
                periodsState.RecordExists = true;
                periodsState.ETag = string.Empty;
            }
            else
            {
                throw new InvalidOperationException($"Тип [{grainState.GetType().Name}] не поддерживается этим хранилищем состояния");
            }
        }

        public async Task WriteStateAsync<T>(string stateName, GrainId grainId, IGrainState<T> grainState)
        {
            if (grainState is IGrainState<PeriodsState> periodsState)
            {
                using var scope = serviceProvider.CreateScope();

                var dbContext = scope.ServiceProvider.GetRequiredService<PeriodsDbContext>();

                var periods = await dbContext.Periods
                    .AsNoTracking()
                    .ToListAsync();

                var storedPeriods = periods.Select(x => new EduPeriod(x.EduYear, x.EduTerm));
                var actualPeriods = periodsState.State.Available.Select(x => new EduPeriod(new EduYear(x.EduYear), new EduTerm(x.EduTerm)));

                var periodsForInsert = actualPeriods.Except(storedPeriods);
                var periodsForDelete = storedPeriods.Except(actualPeriods);

                if (periodsForInsert.Any())
                {
                    dbContext.Periods
                        .AddRange(periodsForInsert.Select(x => new PeriodEntity(x)));

                    await dbContext.SaveChangesAsync();
                }

                if (periodsForDelete.Any())
                {
                    foreach (var period in periodsForDelete)
                    {
                        await dbContext.Periods
                            .Where(x => x.EduYear == period.Year)
                            .Where(x => x.EduTerm == period.Term)
                            .ExecuteDeleteAsync();
                    }
                }

                var currentEduYear = periodsState.State.Current is not null ? new EduYear(periodsState.State.Current.EduYear) : null;
                var currentEduTerm = periodsState.State.Current is not null ? new EduTerm(periodsState.State.Current.EduTerm) : null;

                await dbContext.Periods.ExecuteUpdateAsync(x => x.SetProperty(p => p.IsCurrent, p => p.EduYear == currentEduYear && p.EduTerm == currentEduTerm));
            }
            else
            {
                throw new InvalidOperationException($"Тип [{grainState.GetType().Name}] не поддерживается этим хранилищем состояния");
            }
        }

        public Task ClearStateAsync<T>(string stateName, GrainId grainId, IGrainState<T> grainState)
        {
            throw new InvalidOperationException("Удаление списка семестров запрещено");
        }
    }
}
