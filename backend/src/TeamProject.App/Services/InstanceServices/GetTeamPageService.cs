using Ardalis.Result;
using TeamProject.App.DTO.Outgoing.Person;
using TeamProject.App.DTO.Outgoing.Team;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.GitLab;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Integrations.GitLab.Contract;
using TeamProject.Modules.Users.Contract.Models;

namespace TeamProject.App.Services.InstanceServices
{
    public class GetTeamPageService(
        IConfiguration configuration,
        ICoreDbContext dbContext,
        IGitLabService gitLabService,
        ILogger<GetTeamPageService> logger)
    {
        private readonly string? gitlabUrl = configuration["GITLAB_URL"];

        public async Task<Result<TeamDTO>> GetTeamPageAsync(IAuthenticatedUser user, InstanceId instanceId, CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(instanceId, cancellationToken);

            if (projectInstance is null)
            {
                return Result.NotFound();
            }

            if (!projectInstance.HasPermissionToView(user))
            {
                return Result.Forbidden();
            }

            string? gitlabGroupUrl = null;
            var userAccessLevels = new Dictionary<UserGuid, GitLabAccessLevel>();

            if (projectInstance.GitLabGroupId is not null)
            {
                if (!string.IsNullOrEmpty(gitlabUrl))
                {
                    gitlabGroupUrl = $"{gitlabUrl}/{projectInstance.Id}";
                }

                try
                {
                    var gitLabGroupMembers = await gitLabService.GetGroupMembersAsync(projectInstance.GitLabGroupId, cancellationToken);

                    var personTasks = new List<Task<PersonDetails>>();

                    if (projectInstance.ThematicGroups.Main.CuratorId is not null)
                    {
                        personTasks.Add(projectInstance.ThematicGroups.Main.GetCuratorAsync(cancellationToken));
                    }

                    foreach (var tg in projectInstance.ThematicGroups.Additional)
                    {
                        if (tg.CuratorId is not null)
                        {
                            personTasks.Add(tg.GetCuratorAsync(cancellationToken));
                        }
                    }

                    foreach (var student in projectInstance.GetParticipants())
                    {
                        personTasks.Add(student.GetPersonAsync(cancellationToken));
                    }

                    var persons = await Task.WhenAll(personTasks);

                    foreach (var person in persons)
                    {
                        var gitLabGroupMember = gitLabGroupMembers
                            .Where(x => x.GitLabUserId == person.GitLabId)
                            .SingleOrDefault();

                        userAccessLevels.TryAdd(person.Guid, gitLabGroupMember?.GitLabAccessLevel ?? GitLabAccessLevel.Developer);
                    }
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "GitLab returned error");
                }
            }

            var thematicGroups = GetThematicGroups(projectInstance);

            var firstThematicGroupsDto = new List<TeamThematicGroupDTO>();
            var secondThematicGroupsDto = new List<TeamThematicGroupDTO>();

            foreach (var thematicGroup in thematicGroups)
            {
                var isMain = thematicGroup.Id == projectInstance.ThematicGroups.Main.Id;

                var isUserTheCurator = projectInstance.IsUserTheCuratorOfTheThematicGroup(user.Guid, thematicGroup.Id);

                var thematicGroupDto = await CreateThematicGroupDtoAsync(user, projectInstance, projectInstance.Project, isMain, thematicGroup, userAccessLevels, cancellationToken);

                if (isUserTheCurator || projectInstance.IsUserTheParticipantOfTheThematicGroup(user.Guid, thematicGroup.Id))
                {
                    firstThematicGroupsDto.Add(thematicGroupDto);
                }
                else
                {
                    secondThematicGroupsDto.Add(thematicGroupDto);
                }
            }

            var thematicGroupsDto = new TeamThematicGroupDTO[firstThematicGroupsDto.Count + secondThematicGroupsDto.Count];

            firstThematicGroupsDto.CopyTo(thematicGroupsDto);
            secondThematicGroupsDto.CopyTo(thematicGroupsDto, firstThematicGroupsDto.Count);

            var canCreateGitLab = !projectInstance.Completed && (user.IsAdmin || projectInstance.IsUserTheMainCurator(user.Guid) && projectInstance.ThematicGroups.Main.Program.HasAccessToGitLab);

            var customer = projectInstance.Project.CustomerPersonName is not null
                ? new TeamCustomerDTO(projectInstance.Project.CustomerPersonName, new PersonContactsDTO()
                {
                    Email = projectInstance.Project.CustomerPersonEmail?.Value,
                }, projectInstance.Project.CustomerOrganizationTitle.Value)
                : null;

            var expertTasks = projectInstance.Experts.Select(async expert =>
            {
                var person = await expert.GetPersonAsync(cancellationToken);

                return new TeamExpertDTO(person.FullName)
                {
                    Organization = expert.OrganizationName,
                    Contacts = new PersonContactsDTO()
                    {
                        Email = person.EmailAddress?.Value,
                        Phone = person.PhoneNumber?.Value,
                    },
                    InvitedByTheTeam = projectInstance.InvitedExperts.Any(invitedExpert => invitedExpert.UserId == expert.PersonId),
                };
            });

            var experts = await Task.WhenAll(expertTasks);

            return new TeamDTO(
                customer,
                thematicGroupsDto,
                experts,
                canCreateGitLab,
                gitlabGroupUrl,
                projectInstance.CanInviteExperts(user),
                projectInstance.StudentsLocked,
                projectInstance.CanUnlockTeam(user));
        }

        private static List<ProjectInstance.ProjectInstanceThematicGroup> GetThematicGroups(ProjectInstance instanceAggregate)
        {
            var size = instanceAggregate.ThematicGroups.Additional.Count() + 1;

            var thematicGroups = new List<ProjectInstance.ProjectInstanceThematicGroup>(size)
            {
                instanceAggregate.ThematicGroups.Main
            };

            thematicGroups.AddRange(instanceAggregate.ThematicGroups.Additional);

            return thematicGroups;
        }

        private static async Task<TeamThematicGroupDTO> CreateThematicGroupDtoAsync(
            IAuthenticatedUser authenticatedUser,
            ProjectInstance projectInstance,
            ProjectEntity project,
            bool isMain,
            ProjectInstance.ProjectInstanceThematicGroup thematicGroup,
            Dictionary<UserGuid, GitLabAccessLevel> userAccessLevels,
            CancellationToken cancellationToken = default)
        {
            var dtoProgram = new TeamProgramDTO(thematicGroup.Program.Title, thematicGroup.Program.Code.ToString());

            TeamCuratorDTO? curatorDto = null;

            if (thematicGroup.CuratorId is not null)
            {
                var person = await thematicGroup.GetCuratorAsync(cancellationToken);

                curatorDto = CreateCuratorDTO(person, userAccessLevels);
            }

            var mapStudentTasks = thematicGroup.Students
                .Select(async x =>
                {
                    var user = await x.GetPersonAsync(cancellationToken);

                    var dtoUserContacts = new PersonContactsDTO()
                    {
                        Phone = user.PhoneNumber?.Value,
                        Email = user.EmailAddress?.Value,
                    };

                    var dto = new TeamStudentDTO(x.Id, x.UserGuid, x.StudentId, user.FullName, user.AvatarUrl?.ToString(), dtoUserContacts)
                    {
                        GroupName = x.GroupName,
                        Role = x.Role,
                        CompetencyBasedRole = x.CompetencyBasedRole,
                    };

                    if (userAccessLevels.TryGetValue(x.UserGuid, out var accessLevel))
                    {
                        dto.GitlabAccessLevelId = GitLabAccessLevel.Save(accessLevel);
                    }

                    return dto;
                });

            var studentsDto = (await Task.WhenAll(mapStudentTasks)).OrderBy(x => x.Fullname);

            var permissionsDto = new TeamPermissionsDTO()
            {
                CanChangeRole = projectInstance.CanChangeParticipantRole(authenticatedUser),
                CanChangeCompetencyBasedRole =
                    authenticatedUser.IsAdmin ||
                    projectInstance.IsUserTheMainCurator(authenticatedUser.Guid) ||
                    projectInstance.IsUserTheCuratorOfTheThematicGroup(authenticatedUser.Guid, thematicGroup.Id),
            };

            HashSet<string> competencyBasedRoles = [];

            foreach (var role in project.ThematicGroups.Where(x => x.Id == thematicGroup.Id).Single().CompetencyBasedRoles)
            {
                competencyBasedRoles.Add(role);
            }

            foreach (var student in thematicGroup.Students)
            {
                if (!string.IsNullOrWhiteSpace(student.CompetencyBasedRole))
                {
                    competencyBasedRoles.Add(student.CompetencyBasedRole);
                }
            }

            return new TeamThematicGroupDTO(isMain, dtoProgram, curatorDto, studentsDto, competencyBasedRoles, permissionsDto);
        }

        private static TeamCuratorDTO CreateCuratorDTO(IPersonDetails personDetails, Dictionary<UserGuid, GitLabAccessLevel> userAccessLevels)
        {
            var dtoUserContacts = new PersonContactsDTO()
            {
                Phone = personDetails.PhoneNumber?.Value,
                Email = personDetails.EmailAddress?.Value,
            };

            var dto = new TeamCuratorDTO(personDetails.Guid, personDetails.FullName, personDetails.AvatarUrl?.ToString(), dtoUserContacts);

            if (userAccessLevels.TryGetValue(personDetails.Guid, out var accessLevel))
            {
                dto.GitlabAccessLevelId = GitLabAccessLevel.Save(accessLevel);
            }

            return dto;
        }
    }
}
