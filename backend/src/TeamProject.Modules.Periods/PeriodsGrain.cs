using System.Collections.ObjectModel;
using TeamProject.Domain.ValueObjects.Period;
using TeamProject.Modules.Periods.Contract;

namespace TeamProject.Modules.Periods
{
    internal class PeriodsGrain(
        [PersistentState(nameof(PeriodsState), nameof(PeriodsState))] IPersistentState<PeriodsState> ps) : Grain, IPeriodsGrain
    {
        public Task<ReadOnlyCollection<EduPeriod>> GetAvailablePeriodsAsync(CancellationToken cancellationToken = default)
        {
            if (ps.RecordExists)
            {
                var available = ps.State.Available
                    .OrderBy(x => x.EduYear)
                    .ThenBy(x => x.EduTerm)
                    .Select(x => new EduPeriod(new EduYear(x.EduYear), new EduTerm(x.EduTerm)))
                    .ToArray()
                    .AsReadOnly();

                return Task.FromResult(available);
            }
            else
            {
                throw new InvalidOperationException("Данные о периодах отсутствуют");
            }
        }

        public async Task<EduPeriod> GetCurrentPeriodAsync(CancellationToken cancellationToken = default)
        {
            if (ps.RecordExists)
            {
                if (ps.State.Current is not null)
                {
                    return new EduPeriod(new EduYear(ps.State.Current.EduYear), new EduTerm(ps.State.Current.EduTerm));
                }
                else
                {
                    return (await GetAvailablePeriodsAsync(cancellationToken)).Last();
                }
            }
            else
            {
                throw new InvalidOperationException("Данные о периодах отсутствуют");
            }
        }

        public async Task CreateAsync(EduYear eduYear, EduTerm eduTerm, CancellationToken cancellationToken = default)
        {
            ps.State.Available.Add(new PeriodsState.EduPeriodItem(eduYear.GetValue(), eduTerm.GetValue()));

            await ps.WriteStateAsync();
        }

        public async Task DeleteAsync(EduYear eduYear, EduTerm eduTerm, CancellationToken cancellationToken = default)
        {
            var period = new PeriodsState.EduPeriodItem(eduYear.GetValue(), eduTerm.GetValue());

            if (period.Equals(ps.State.Current))
            {
                ps.State.Current = null;
            }

            ps.State.Available.Remove(period);

            await ps.WriteStateAsync();
        }

        public async Task SetCurrentAsync(EduYear eduYear, EduTerm eduTerm, CancellationToken cancellationToken = default)
        {
            var period = new PeriodsState.EduPeriodItem(eduYear.GetValue(), eduTerm.GetValue());

            if (ps.State.Available.Contains(period))
            {
                ps.State.Current = period;

                await ps.WriteStateAsync(cancellationToken);
            }
            else
            {
                throw new InvalidOperationException("Выбранный период отсутствует среди доступных для выбора");
            }
        }
    }
}
