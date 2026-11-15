using TeamProject.Domain.Shared.Exceptions;
using TeamProject.Domain.ValueObjects.EduProgram;
using TeamProject.Domain.ValueObjects.Period;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Projects.Contract;
using TeamProject.Projects.Contract.Models;
using TeamProject.Projects.Domain.Entities;
using TeamProject.Projects.Domain.Interfaces;
using TeamProject.Projects.Services;

namespace TeamProject.Projects.API
{
    internal class ProjectsModuleAPI(
        IProjectRepository dbContext,
        IProjectProvider projectProvider,
        UpdateProjectService updateProjectService,
        RemoveExpertService removeExpertService) : IProjectsModuleAPI
    {
        public async Task<Project> GetProjectAsync(ProjectId projectId, CancellationToken cancellationToken = default)
        {
            var entity = await dbContext.GetByIdAsync(projectId, cancellationToken) ?? throw new EntityDoesNotExistException("Project entity does not exist");

            return MapEntity(entity);
        }

        public async Task<IEnumerable<ProgramId>> GetProjectsProgramIdsAsync(CancellationToken cancellationToken = default)
        {
            return await dbContext.GetProjectsProgramIdsAsync(cancellationToken);
        }

        public async Task<Project> GetByThematicGroupIdAsync(ThematicGroupId thematicGroupId, CancellationToken cancellationToken = default)
        {
            var entity = await dbContext.GetByThematicGroupIdAsync(thematicGroupId, cancellationToken) ?? throw new EntityDoesNotExistException("Project entity does not exist");

            return MapEntity(entity);
        }

        public async Task<byte[]> DownloadProjectAttachmentAsync(int projectAttachmentId, CancellationToken cancellationToken = default)
        {
            return await projectProvider.DownloadProjectAttachmentAsync(projectAttachmentId, cancellationToken);
        }

        private static Project MapEntity(ProjectEntity entity)
        {
            var attachments = entity.Attachments.Select(x => new Project.ProjectAttachment(x.Id, x.Name, x.Link));

            var thematicGroups = entity.ThematicGroups.Select(x => new Project.ProjectThematicGroup()
            {
                Id = x.Id,
                IsMain = x.IsMain,
                ProgramId = x.ProgramId,
                ShortTitle = x.ShortTitle,
                TitleForDiploma = x.TitleForDiploma,
                Level = x.Level,
                Category = x.Category,
                Description = x.Description,
                Result = x.Result,
                Criteria = x.Criteria,
                Experts = x.Experts,
                Resources = x.Resources.Select(x => new Project.ProjectThematicGroupResource(x.Name, x.Description)).ToList().AsReadOnly(),
                Competences = x.Competences,
                CompetencyBasedRoles = x.CompetencyBasedRoles,
            });

            var experts = entity.ProjectExperts.Select(x => new Project.ProjectExpert(x.PersonId, x.PersonName, x.OrganizationId, x.OrganizationName, x.Email, x.Phone));

            var customerPerson = !string.IsNullOrEmpty(entity.CustomerPersonName)
                ? new Project.ProjectPerson(entity.CustomerUserGuid, entity.CustomerPersonName, entity.CustomerPersonEmail, entity.CustomerPersonPhone)
                : null;

            var extraProgram = entity.ExtraProgram is not null
                ? new Project.ProjectExtraProgram(entity.ExtraProgram.ProgramId, entity.ExtraProgram.Code, entity.ExtraProgram.Name)
                : null;

            return new Project()
            {
                Id = entity.Id,
                EduPeriod = new EduPeriod(entity.EduYear, entity.EduTerm),
                Kind = entity.Kind,
                PassportNumber = entity.PassportNumber,
                Title = entity.Title,
                Description = entity.Description,
                Goal = entity.Goal,
                Result = entity.Result,
                Criteria = entity.Criteria,
                Experts = entity.Experts,
                Customer = new Project.ProjectCustomer(entity.CustomerOrganizationId, entity.CustomerOrganizationTitle, customerPerson),
                Categories = entity.Categories,
                ExternalCurator = null,
                Attachments = attachments.ToList().AsReadOnly(),
                ThematicGroups = thematicGroups.ToList().AsReadOnly(),
                ProjectExperts = experts.ToList().AsReadOnly(),
                ExtraProgram = extraProgram,
            };
        }

        public async Task<bool> UpdateProjectAsync(string payload, CancellationToken cancellationToken = default)
        {
            return await updateProjectService.UpdateProjectAsync(payload, cancellationToken);
        }

        public async Task<bool> RemoveExpertAsync(string payload, CancellationToken cancellationToken = default)
        {
            return await removeExpertService.RemoveExpertAsync(payload, cancellationToken);
        }

        public async Task UpdateCustomerPersonsAsync(UserGuid userId, string fullname, EmailAddress? emailAddress, PhoneNumber? phoneNumber, CancellationToken cancellationToken = default)
        {
            var projectIds = await dbContext.GetProjectIdsByCustomerPersonIdAsync(userId, cancellationToken);

            foreach (var projectId in projectIds)
            {
                var project = await dbContext.GetByIdAsync(projectId, cancellationToken);

                if (project is null) continue;

                project.SetCustomer(userId, fullname, emailAddress, phoneNumber);
            }

            await dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateExpertPersonsAsync(UserGuid userId, string fullname, EmailAddress? emailAddress, PhoneNumber? phoneNumber, CancellationToken cancellationToken = default)
        {
            var projectIds = await dbContext.GetProjectIdsByExpertPersonIdAsync(userId, cancellationToken);

            foreach (var projectId in projectIds)
            {
                var project = await dbContext.GetByIdAsync(projectId, cancellationToken);

                if (project is null) continue;

                project.UpdateExpertPerson(userId, fullname, emailAddress, phoneNumber);
            }

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
