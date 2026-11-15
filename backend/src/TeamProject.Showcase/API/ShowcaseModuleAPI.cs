using Microsoft.EntityFrameworkCore;
using TeamProject.Showcase.Contract;
using TeamProject.Showcase.Contract.Models;
using TeamProject.Showcase.Data;
using TeamProject.Showcase.Data.Entities;

namespace TeamProject.Showcase.API
{
    internal class ShowcaseModuleAPI(ShowcaseDbContext dbContext) : IShowcaseModuleAPI
    {
        public async Task UpdateShowcaseItemAsync(ShowcaseSite source, CancellationToken cancellationToken = default)
        {
            var entity = await dbContext.Showcase
                .Where(x => x.Id == source.Id)
                .SingleOrDefaultAsync(cancellationToken);

            if (entity is null)
            {
                entity = new ShowcaseSiteEntity(source.Id, source.ProjectId, source.EduPeriod);

                dbContext.Showcase.Add(entity);
            }
            else
            {
                entity.SetProjectId(source.ProjectId);
                entity.SetEduPeriod(source.EduPeriod);
            }
            entity.SetProjectTitle(source.ProjectTitle);
            entity.SetCustomerOrganizationName(source.Customer.OrganizationName);

            entity.Completed = source.Completed;
            entity.ImageId = source.ImageId;
            entity.HasExternalCurator = source.HasExternalCurator;
            entity.UpdatedAt = DateTime.UtcNow;

            entity.SetStatus(source.Status);
            entity.SetShowcases(source.Showcases);
            entity.SetCategories(source.Categories);
            entity.SetProgramHeadUserIds(source.ProgramHeadUserIds);
            entity.SetExpertOrganizations(source.Experts.Select(x => x.OrganizationName));
            entity.SetEduPrograms(source.Programs.Select(x => new ShowcaseSiteEntity.EduProgramEntity(x.Id, x.Title)));

            if (source.ExtraProgram is not null)
            {
                entity.SetExtraProgram(source.ExtraProgram.Id, source.ExtraProgram.Code, source.ExtraProgram.Name);
            }
            else
            {
                entity.RemoveExtraProgram();
            }

            entity.SetExpertsScore(source.ExpertsScore);
            entity.SetDifficultyLevel(source.DifficultyLevel);

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
