using TeamProject.Catalog.Contract;
using TeamProject.Catalog.Contract.Models;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.ProjectInstance;

namespace TeamProject.App.Services.UpdateServices
{
    public class UpdateCatalogueItemService(ICoreDbContext dbContext, ICatalogModule catalogModule, ILogger<UpdateCatalogueItemService> logger)
    {
        public async Task UpdateWorkspaceIndexAsync(InstanceId instanceId, CancellationToken cancellationToken)
        {
            ProjectInstance? projectInstance = null;
            try
            {
                projectInstance = await dbContext.GetProjectInstanceByIdAsync(instanceId, cancellationToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Элемент каталога [{id}] не обновлен", instanceId.Value);
                return;
            }

            if (projectInstance is null)
            {
                return;
            }

            var mainProgramHead = await GetMainProgramHeadAsync(projectInstance, cancellationToken);
            var mainCurator = await GetMainCuratorAsync(projectInstance, cancellationToken);
            var curators = await GetAdditionalCuratorsAsync(projectInstance, cancellationToken);
            var students = await GetStudentsAsync(projectInstance, cancellationToken);

            var entity = new CatalogItemDTO()
            {
                Id = projectInstance.Id,
                ProjectId = projectInstance.Project.Id,
                InstanceNumber = projectInstance.Number,
                IsActive = !projectInstance.Completed,
                EduYear = projectInstance.Project.EduYear,
                EduTerm = projectInstance.Project.EduTerm,
                ProjectKind = projectInstance.Project.Kind,
                PassportNumber = projectInstance.Project.PassportNumber,
                Title = projectInstance.Project.Title,
                ShortTitles = projectInstance.Project.ThematicGroups.Select(x => x.ShortTitle),
                TitlesForDiploma = projectInstance.Project.ThematicGroups.Select(x => x.TitleForDiploma),
                Description = projectInstance.Project.Description,
                CustomerOrganizationId = projectInstance.Project.CustomerOrganizationId,
                CustomerOrganizationName = projectInstance.Project.CustomerOrganizationTitle,
                NumberOfStudents = projectInstance.GetParticipants().Count(),
                NumberOfIterations = projectInstance.Iterations.Count,
                MainProgramHead = mainProgramHead,
                MainCurator = mainCurator,
                AdditionalCurators = curators,
                Students = students,
                ProgramIds = projectInstance.Project.ThematicGroups.Select(x => x.ProgramId),
                UserIds = projectInstance.GetUserIds(),
            };
            await catalogModule.UpdateAsync(entity, cancellationToken);
        }

        private static async Task<CatalogItemDTO.PrimaryProgramHead?> GetMainProgramHeadAsync(ProjectInstance instanceAggregate, CancellationToken cancellationToken = default)
        {
            if (instanceAggregate.ThematicGroups.Main.Program.ManagerId is not null)
            {
                var person = await instanceAggregate.ThematicGroups.Main.Program.GetProgramManagerAsync(cancellationToken);

                return new(person.Guid); //, person.FullName);
            }

            return null;
        }

        private static async Task<CatalogItemDTO.PrimaryCurator?> GetMainCuratorAsync(ProjectInstance instanceAggregate, CancellationToken cancellationToken = default)
        {
            if (instanceAggregate.ThematicGroups.Main.CuratorId is not null)
            {
                var person = await instanceAggregate.ThematicGroups.Main.GetCuratorAsync(cancellationToken);

                var isExternal = instanceAggregate.Project.ExternalCuratorId is not null && instanceAggregate.ThematicGroups.Main.CuratorId == instanceAggregate.Project.ExternalCuratorId;

                return new(person.Guid, person.FullName, person.AvatarUrl?.ToString(), isExternal);
            }

            return null;
        }

        private static async Task<IEnumerable<CatalogItemDTO.Curator>> GetAdditionalCuratorsAsync(ProjectInstance instanceAggregate, CancellationToken cancellationToken = default)
        {
            var mapTasks = instanceAggregate.ThematicGroups.Additional
                .Where(tg => tg.CuratorId is not null)
                .Select(async tg =>
                {
                    var person = await tg.GetCuratorAsync(cancellationToken);

                    return new CatalogItemDTO.Curator(person.Guid, person.FullName, person.AvatarUrl?.ToString());
                });

            return await Task.WhenAll(mapTasks);
        }

        private static async Task<IEnumerable<CatalogItemDTO.Student>> GetStudentsAsync(ProjectInstance projectInstance, CancellationToken cancellationToken = default)
        {
            var mapTasks = projectInstance.GetParticipants().Select(async student =>
            {
                var person = await student.GetPersonAsync(cancellationToken);

                return new CatalogItemDTO.Student(person.Guid, person.FullName, person.AvatarUrl?.ToString(), student.Role);
            });

            return await Task.WhenAll(mapTasks);
        }
    }
}
