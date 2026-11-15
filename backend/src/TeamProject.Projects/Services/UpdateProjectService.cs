using Microsoft.Extensions.Logging;
using System.Text.Json;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Users.Contract;
using TeamProject.Modules.Users.Contract.Commands;
using TeamProject.Projects.Contract.Models;
using TeamProject.Projects.Domain.Entities;
using TeamProject.Projects.Domain.Interfaces;
using TeamProject.Projects.Services.Parsers;

namespace TeamProject.Projects.Services
{
    internal class UpdateProjectService(
        IProjectRepository projectRepository,
        IUsersModule usersModule,
        ILogger<UpdateProjectService> logger)
    {
        public async Task<bool> UpdateProjectAsync(string payload, CancellationToken cancellationToken = default)
        {
            try
            {
                await SaveAsync(ParseJson(payload), cancellationToken);

                return true;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Не удалось обработать пакет с данными о проекте");

                return false;
            }
        }

        private static Project ParseJson(string payload)
        {
            using JsonDocument document = JsonDocument.Parse(payload);

            return new ProjectParser(document.RootElement).Parse();
        }

        public async Task SaveAsync(Project projectData, CancellationToken cancellationToken)
        {
            logger.LogInformation("Для проекта #{projectId} получены обновленные данные, запускается их обработка", projectData.Id);

            if (projectData.Customer.Person is not null)
            {
                var extUser = projectData.Customer.Person;

                await EnsureExternalUserExists(extUser.Id, extUser.FullName, extUser.EmailAddress, extUser.PhoneNumber, cancellationToken);
            }

            if (projectData.ExternalCurator is not null)
            {
                var extUser = projectData.ExternalCurator;

                await EnsureExternalUserExists(extUser.Id, extUser.FullName, extUser.EmailAddress, extUser.PhoneNumber, cancellationToken);
            }

            var projectEntity = await projectRepository.GetByIdAsync(projectData.Id, cancellationToken);

            if (projectEntity is null)
            {
                projectEntity = ProjectEntity.Create(projectData.Id, projectData.EduPeriod, projectData.Title, projectData.Kind, projectData.PassportNumber, projectData.Customer.OrganizationId, projectData.Customer.OrganizationName);

                projectRepository.Add(projectEntity);
            }
            else
            {
                projectEntity.SetEduPeriod(projectData.EduPeriod);
                projectEntity.SetTitle(projectData.Title);
                projectEntity.SetKind(projectData.Kind);
                projectEntity.SetPassportNumber(projectData.PassportNumber);
                projectEntity.SetCustomerOrganizationId(projectData.Customer.OrganizationId);
                projectEntity.SetCustomerOrganizationTitle(projectData.Customer.OrganizationName);
            }

            projectEntity.SetDescription(projectData.Description);
            projectEntity.SetGoal(projectData.Goal);
            projectEntity.SetResult(projectData.Result);
            projectEntity.SetCriteria(projectData.Criteria);
            projectEntity.SetExperts(projectData.Experts);

            if (projectData.Customer.Person is not null)
            {
                projectEntity.SetCustomer(projectData.Customer.Person.Id, projectData.Customer.Person.FullName, projectData.Customer.Person.EmailAddress, projectData.Customer.Person.PhoneNumber);
            }
            else
            {
                projectEntity.RemoveCustomer();
            }

            projectEntity.SetExternalCuratorPersonGuid(projectData.ExternalCurator?.Id);
            projectEntity.SetCategories(projectData.Categories);

            projectEntity.SetAttachments(projectData.Attachments.Select(x => new ProjectAttachmentEntity(x.Id, x.Name, x.Link)));

            foreach (var tGroupData in projectData.ThematicGroups)
            {
                projectEntity.AddOrUpdateThematicGroup(tGroupData.Id, tGroupData.ProgramId, tGroupData.IsMain, tGroupData.Level, tGroupData.Category, tGroupData.ShortTitle, tGroupData.TitleForDiploma);

                var thematicGroupEntity = projectEntity.GetThematicGroupById(tGroupData.Id);

                thematicGroupEntity.SetDescription(tGroupData.Description);
                thematicGroupEntity.SetResult(tGroupData.Result);
                thematicGroupEntity.SetExperts(tGroupData.Experts);
                thematicGroupEntity.SetCriteria(tGroupData.Criteria);
                thematicGroupEntity.SetResources(tGroupData.Resources.Select(x => new ProjectResource(x.Name, x.Description)));
                thematicGroupEntity.SetCompetencyBasedRoles(tGroupData.CompetencyBasedRoles);
            }

            var externalTGroupIds = projectData.ThematicGroups.Select(y => y.Id).ToHashSet();
            var internalTGroupIds = projectEntity.ThematicGroups.Select(x => x.Id).ToHashSet();

            foreach (var tGroupId in internalTGroupIds.Except(externalTGroupIds))
            {
                projectEntity.RemoveThematicGroup(tGroupId);
            }

            var externalExpertIds = projectData.ProjectExperts.Select(y => y.PersonId).ToHashSet();
            var internalExpertIds = projectEntity.ProjectExperts.Select(x => x.PersonId).ToHashSet();

            foreach (var personId in externalExpertIds.Except(internalExpertIds))
            {
                var extExpert = projectData.ProjectExperts.Single(x => x.PersonId == personId);

                await EnsureExternalUserExists(personId, extExpert.PersonName, extExpert.EmailAddress, extExpert.PhoneNumber, cancellationToken);

                projectEntity.AddExpert(personId, extExpert.PersonName, extExpert.OrganizationId, extExpert.OrganizationName, extExpert.EmailAddress, extExpert.PhoneNumber);
            }

            foreach (var personId in internalExpertIds.Except(externalExpertIds))
            {
                projectEntity.RemoveExpert(personId);
            }

            if (projectData.ExtraProgram is not null)
            {
                projectEntity.SetExtraProgram(projectData.ExtraProgram.Id, projectData.ExtraProgram.Code, projectData.ExtraProgram.Name);
            }
            else
            {
                projectEntity.RemoveExtraProgram();
            }

            if (0 < await projectRepository.SaveChangesAsync(cancellationToken))
            {
                logger.LogInformation("Проект #{projectId} обновлен", projectData.Id);
            }
        }

        private async Task EnsureExternalUserExists(UserGuid id, string FullName, EmailAddress? emailAddress, PhoneNumber? phoneNumber, CancellationToken cancellationToken = default)
        {
            var person = usersModule.GetPerson(id);

            if (!await person.ExistsAsync(cancellationToken))
            {
                try
                {
                    await usersModule.GetOrCreateAsync(id, cancellationToken);
                }
                catch
                {
                    var cmd = new CreateUserCommand(id, new(id.ToString()), FullName, null, emailAddress, phoneNumber, true);

                    await usersModule.CreateUserAsync(cmd, cancellationToken);
                }
            }
        }
    }
}
