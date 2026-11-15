using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Text.Json;
using TeamProject.Domain.ValueObjects.EduProgram;
using TeamProject.Shared;
using TeamProject.Showcase.Data;
using TeamProject.Showcase.Data.Entities;
using TeamProject.Showcase.Queries;

namespace TeamProject.Showcase.Services
{
    internal class GetShowcaseService(ShowcaseDbContext dbContext)
    {
        public async Task<Paginated<ShowcaseSiteEntity>> GetShowcaseAsync(GetShowcaseQuery request, CancellationToken cancellationToken = default)
        {
            var query = dbContext.Showcase
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(request.Status))
            {
                query = query.Where(x => x.Status == request.Status);
            }

            if (request.EduYear is not null)
            {
                query = query.Where(x => x.EduYear == request.EduYear);

                if (request.EduTerm is not null)
                {
                    query = query.Where(x => x.EduTerm == request.EduTerm);
                }
            }

            if (request.ProgramIds is not null && request.ProgramIds.Any())
            {
                HashSet<ProgramId> selectedProgramIds = [];

                foreach (var programId in request.ProgramIds)
                {
                    selectedProgramIds.Add(programId);

                    foreach (var similarProgramId in EduProgramGroups.GetSimilarProgramIds(programId))
                    {
                        selectedProgramIds.Add(similarProgramId);
                    }
                }

                var jsonValues = selectedProgramIds.Select(programId =>
                {
                    List<Dictionary<string, int>> a = [new() { { "id", programId.Value } }];

                    return JsonSerializer.Serialize(a, jsonSerializerOptions);
                });

                query = query.Where(x => jsonValues.Any(val => EF.Functions.JsonContains(EF.Property<string>(x, "programsJson"), val)));
            }

            if (request.ExtraProgramIds is not null && request.ExtraProgramIds.Any())
            {
                var jsonValues = request.ExtraProgramIds.Select(programId =>
                {
                    Dictionary<string, int> a = new() { { "id", programId } };

                    return JsonSerializer.Serialize(a, jsonSerializerOptions);
                });

                query = query.Where(x => x.ExtraProgram != null && jsonValues.Any(val => EF.Functions.JsonContains(x.ExtraProgram, val)));
            }

            if (request.Categories != Domain.ValueObjects.Project.ProjectCategories.None)
            {
                Expression<Func<ShowcaseSiteEntity, bool>> expression = x => false;

                if (request.Categories.HasFlag(Domain.ValueObjects.Project.ProjectCategories.Digital))
                {
                    expression = Or(expression, x => x.IsDigital);
                }

                if (request.Categories.HasFlag(Domain.ValueObjects.Project.ProjectCategories.Social))
                {
                    expression = Or(expression, x => x.IsSocial);
                }

                if (request.Categories.HasFlag(Domain.ValueObjects.Project.ProjectCategories.Umnots))
                {
                    expression = Or(expression, x => x.IsUmnots);
                }

                if (request.Categories.HasFlag(Domain.ValueObjects.Project.ProjectCategories.Development))
                {
                    expression = Or(expression, x => x.IsDevelopment);
                }

                query = query.Where(expression);
            }

            if (request.OnlyWithExperts)
            {
                query = query.Where(x => EF.Property<string>(x, "expertsJson") != "[]");
            }

            if (request.ProgramHeadUserId is not null)
            {
                string filterValue = request.ProgramHeadUserId.Value.ToString();

                query = query
                    .Where(x => EF.Property<Guid[]>(x, "programManagerIds").Contains(request.ProgramHeadUserId.Value))
                    .Where(x => x.Completed); // РОПы могут видеть только завершенные проекты
            }

            if (request.ShowcaseType.HasValue)
            {
                query = query.Where(x => (x.Showcases & request.ShowcaseType.Value) != 0);
            }

            if (request.ExpertsScores is not null && request.ExpertsScores.Any())
            {
                Expression<Func<ShowcaseSiteEntity, bool>> expression = x => false;
                foreach (var minmax in request.ExpertsScores)
                {
                    expression = Or(expression, x => x.ExpertsScore.HasValue && (minmax.MinValue <= x.ExpertsScore.Value) && (x.ExpertsScore.Value <= minmax.MaxValue));
                }
                query = query.Where(expression);
            }

            if (request.OnlyWithExternalCurator)
            {
                query = query.Where(x => x.HasExternalCurator);
            }

            if (request.DifficultyLevels is not null && request.DifficultyLevels.Any())
            {
                Expression<Func<ShowcaseSiteEntity, bool>> expression = x => false;
                foreach (var difficultyLevel in request.DifficultyLevels)
                {
                    expression = Or(expression, x => x.DifficultyLevel == difficultyLevel);
                }
                query = query.Where(expression);
            }

            if (request.CustomerOrgNames is not null && request.CustomerOrgNames.Any())
            {
                Expression<Func<ShowcaseSiteEntity, bool>> expression = x => false;
                foreach (var orgName in request.CustomerOrgNames)
                {
                    expression = Or(expression, x => x.CustomerOrganizationName == orgName);
                }
                query = query.Where(expression);
            }

            if (!string.IsNullOrWhiteSpace(request.SearchText))
            {
                query = query.Where(x => x.FullTextSearchData.Matches(request.SearchText));
            }

            var total = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderByDescending(x => x.UpdatedAt)
                .Skip((request.Pagination.PageNumber - 1) * request.Pagination.PageSize)
                .Take(request.Pagination.PageSize)
                .ToArrayAsync(cancellationToken);

            return new Paginated<ShowcaseSiteEntity>(items, total);
        }

        private static Expression<Func<T, bool>> Or<T>(Expression<Func<T, bool>> expr1, Expression<Func<T, bool>> expr2)
        {
            var invokedExpr = Expression.Invoke(expr2, expr1.Parameters.Cast<Expression>());
            return Expression.Lambda<Func<T, bool>>(Expression.OrElse(expr1.Body, invokedExpr), expr1.Parameters);
        }

        private static readonly JsonSerializerOptions jsonSerializerOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        };
    }
}
