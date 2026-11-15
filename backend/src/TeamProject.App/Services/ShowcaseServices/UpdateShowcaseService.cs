using TeamProject.Core.Domain.DbContexts;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.Shared.Exceptions;
using TeamProject.Domain.ValueObjects.Organization;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Projects.Contract;
using TeamProject.Showcase.Contract;
using TeamProject.Showcase.Contract.Models;

namespace TeamProject.App.Services.ShowcaseServices
{
    public class UpdateShowcaseService(
        ICoreDbContext dbContext,
        IShowcaseModuleAPI showcaseModule,
        IProjectsModuleAPI projectsModule)
    {
        public async Task MakeSnapshotAsync(InstanceId instanceId, CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(instanceId, cancellationToken) ?? throw new EntityDoesNotExistException("Entity does not exist");

            var programs = new List<ShowcaseSite.EduProgramDTO>()
            {
                new (projectInstance.ThematicGroups.Main.Program.Id, projectInstance.ThematicGroups.Main.Program.Title),
            };
            programs.AddRange(projectInstance.ThematicGroups.Additional.Select(tg => new ShowcaseSite.EduProgramDTO(tg.Program.Id, tg.Program.Title)));

            var project = await projectsModule.GetProjectAsync(projectInstance.ProjectId, cancellationToken);

            var extraProgramDTO = project.ExtraProgram is not null
                ? new ShowcaseSite.ExtraProgramDTO(project.ExtraProgram.Id, project.ExtraProgram.Code, project.ExtraProgram.Name)
                : null;

            var snapshot = new ShowcaseSite()
            {
                Id = projectInstance.Id,
                Completed = projectInstance.Completed,
                Status = projectInstance.GetSitePublishingStage(),
                EduPeriod = projectInstance.EduPeriod,
                ProjectId = project.Id,
                ProjectTitle = projectInstance.ProjectTitleForSite ?? project.Title,
                Categories = project.Categories,
                ImageId = projectInstance.MainImageIdForSite,
                Programs = programs,
                Customer = new ShowcaseSite.CustomerDTO(project.Customer.OrganizationName),
                Experts = projectInstance.Experts.Select(x => new ShowcaseSite.ExpertDTO(new OrganizationName(x.OrganizationName))),
                ExtraProgram = extraProgramDTO,
                ProgramHeadUserIds = GetProgramHeadUserIds(projectInstance, cancellationToken),
                Showcases = projectInstance.SelectedShowcases,
                ExpertsScore = projectInstance.ExpertsScore,
                HasExternalCurator = projectInstance.Project.ExternalCuratorId is not null,
                DifficultyLevel = projectInstance.DifficultyLevel,
            };

            await showcaseModule.UpdateShowcaseItemAsync(snapshot, cancellationToken);
        }

        private static IEnumerable<UserGuid> GetProgramHeadUserIds(ProjectInstance instance, CancellationToken cancellationToken)
        {
            List<UserGuid> userIds = [];

            if (instance.ThematicGroups.Main.Program.ManagerId is not null)
            {
                userIds.Add(instance.ThematicGroups.Main.Program.ManagerId);
            }

            foreach (var userId in instance.ThematicGroups.Main.Program.AssistantIds)
            {
                userIds.Add(userId);
            }

            foreach (var tg in instance.ThematicGroups.Additional)
            {
                if (tg.Program.ManagerId is not null)
                {
                    userIds.Add(tg.Program.ManagerId);
                }

                foreach (var userId in tg.Program.AssistantIds)
                {
                    userIds.Add(userId);
                }
            }

            return userIds;
        }
    }
}
