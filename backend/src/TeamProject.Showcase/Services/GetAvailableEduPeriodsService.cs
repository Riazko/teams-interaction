using Microsoft.EntityFrameworkCore;
using TeamProject.Domain.ValueObjects.Period;
using TeamProject.Showcase.Data;

namespace TeamProject.Showcase.Services
{
    internal class GetAvailableEduPeriodsService(ShowcaseDbContext dbContext)
    {
        public async Task<IEnumerable<EduPeriod>> GetAvailableEduPeriodsAsync(CancellationToken cancellationToken)
        {
            var eduPeriods = await dbContext.Showcase
                .AsNoTracking()
                .Where(x => x.Status == "published")
                .Select(x => new
                {
                    x.EduYear,
                    x.EduTerm,
                })
                .Distinct()
                .OrderBy(x => x.EduYear)
                .ThenBy(x => x.EduTerm)
                .ToArrayAsync(cancellationToken);

            return eduPeriods.Select(x => new EduPeriod(x.EduYear, x.EduTerm));
        }
    }
}
