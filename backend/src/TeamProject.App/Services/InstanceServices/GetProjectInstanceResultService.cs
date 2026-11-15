using Ardalis.Result;
using Microsoft.EntityFrameworkCore;
using TeamProject.App.DTO.Outgoing.ProjectClosing;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Document;
using TeamProject.Domain.ValueObjects.Organization;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Showcase;

namespace TeamProject.App.Services.InstanceServices
{
    public class GetProjectInstanceResultService(
        TeamProjectDbContext dbContext,
        GetAverageExternalScoreService getAverageExternalScoreService,
        ILogger<GetProjectInstanceResultService> logger)
    {
        public async Task<Result<ProjectInstanceResultDTO>> GetProjectInstanceResultAsync(IAuthenticatedUser user, InstanceId instanceId, CancellationToken cancellationToken)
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

            var documents = projectInstance.GetDocumentsFromTheProjectResultFolder(ProjectInstance.DocumentsGettingOptions.Recursive | ProjectInstance.DocumentsGettingOptions.ExcludeFolders);

            ProjectInstanceResultCuratorDTO? curatorDTO = null;

            if (projectInstance.ThematicGroups.Main.CuratorId is not null)
            {
                var curator = await projectInstance.ThematicGroups.Main.GetCuratorAsync(cancellationToken);

                curatorDTO = new ProjectInstanceResultCuratorDTO()
                {
                    PersonName = curator.FullName,
                };

                if (projectInstance.Project.ExternalCuratorId == projectInstance.ThematicGroups.Main.CuratorId)
                {
                    // TODO: откуда-то вытаскивать организацию, должность и прочие данные внешнего куратора
                }
                else
                {
                    curatorDTO.OrganizationName = OrganizationName.URFU_NAME;
                    curatorDTO.OrganizationLogoUrl = OrganizationName.URFU_LOGO;
                }
            }

            int? averageExternalScore = null;

            try
            {
                averageExternalScore = await getAverageExternalScoreService.CalculateAverageExternalScoreAsync(projectInstance, cancellationToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to get average external score for project instance [{id}]", projectInstance.Id);
            }

            var dto = new ProjectInstanceResultDTO()
            {
                ProjectTitle = projectInstance.Project.Title,
                ProjectGoal = projectInstance.Project.Goal,
                ProjectCategories = new ProjectInstanceResultDTO.ProjectCategoriesDTO()
                {
                    IsDigital = projectInstance.Project.Categories.HasFlag(ProjectCategories.Digital),
                    IsSocial = projectInstance.Project.Categories.HasFlag(ProjectCategories.Social),
                    IsUmnots = projectInstance.Project.Categories.HasFlag(ProjectCategories.Umnots),
                    IsDevelopment = projectInstance.Project.Categories.HasFlag(ProjectCategories.Development),

                },
                IsExamSheetClosed = projectInstance.Completed,
                IsIterationsCompleted = projectInstance.IsIterationsCompleted(),
                IsResultFilesPublished = projectInstance.Publication is not null,
                HasProtocol = projectInstance.Protocol is not null,
                ExpertsScore = projectInstance.ExpertsScore,
                AverageExternalScore = averageExternalScore,
                DifficultyLevel = projectInstance.DifficultyLevel?.ToString() ?? projectInstance.Project.ThematicGroups.Single(x => x.IsMain).Level.ToString(),
                Customer = await GetCustomerDTO(projectInstance, cancellationToken),
                Experts = await GetExpertsDTO(projectInstance, cancellationToken),
                Curator = curatorDTO,
                Images = [],
                Attachments = [],
                Links = [],
            };

            var excludeIds = new HashSet<DocumentId>();

            var reportDoc = documents
                .Where(x => x.IsProjectResultReport)
                .SingleOrDefault();

            if (reportDoc is not null)
            {
                dto.Report = string.IsNullOrEmpty(reportDoc.Link)
                    ? new FileWithTitleDTO(reportDoc.Id.Value, !projectInstance.Completed && projectInstance?.Publication is null, reportDoc.Title)
                    {
                        Type = Path.GetExtension(reportDoc.Filename),
                    }
                    : new FileWithTitleDTO(reportDoc.Id.Value, !projectInstance.Completed && projectInstance?.Publication is null, reportDoc.Link, reportDoc.Title);

                excludeIds.Add(reportDoc.Id);
            }

            if (projectInstance is null)
            {
                return Result.NotFound(); // иначе ругается студия на возможное значение null, видимо какой то баг
            }

            var presentationDoc = documents
                .Where(x => x.IsProjectResultPresentation)
                .SingleOrDefault();

            if (presentationDoc is not null)
            {
                dto.Presentation = string.IsNullOrEmpty(presentationDoc.Link)
                    ? new FileWithTitleDTO(presentationDoc.Id.Value, !projectInstance.Completed && projectInstance?.Publication is null, presentationDoc.Title)
                    {
                        Type = Path.GetExtension(presentationDoc.Filename),
                    }
                    : new FileWithTitleDTO(presentationDoc.Id.Value, !projectInstance.Completed && projectInstance?.Publication is null, presentationDoc.Link, presentationDoc.Title);

                excludeIds.Add(presentationDoc.Id);
            }

            if (projectInstance is null)
            {
                return Result.NotFound(); // иначе ругается студия на возможное значение null, видимо какой то баг
            }

            dto.ProjectTitle = projectInstance.ProjectTitleForSite;
            dto.ProjectGoal = projectInstance.ProjectGoalForSite;
            dto.ProjectResult = projectInstance.ProjectResultForSite;

            if (projectInstance.MainImageIdForSite is not null)
            {
                var previewDoc = documents
                    .Where(x => x.Id == projectInstance.MainImageIdForSite)
                    .SingleOrDefault();

                if (previewDoc is not null)
                {
                    dto.Preview = new FileWithTitleDTO(previewDoc.Id.Value, true, previewDoc.Title);

                    excludeIds.Add(previewDoc.Id);
                }
            }

            foreach (var imageId in projectInstance.ImageIdsForSite)
            {
                excludeIds.Add(imageId);
            }

            dto.Images = documents
                .Where(x => projectInstance.ImageIdsForSite.Contains(x.Id))
                .Select(x => new FileWithTitleDTO(x.Id.Value, true, x.Title));

            dto.TeamFeedback = projectInstance.StudentsFeedback;

            if (dto.Curator is not null)
            {
                dto.Curator.Feedback = projectInstance.CuratorFeedback;
            }

            dto.ProgramHeadFeedback = projectInstance.ProgramHeadFeedback;
            dto.AdminFeedback = projectInstance.AdminFeedback;

            dto.RecommendedByStudents = projectInstance.RecommendedByStudents;
            dto.RecommendedByCurator = projectInstance.RecommendedByCurator;
            dto.RecommendedByProgramHead = projectInstance.RecommendedByProgramHead;
            dto.RecommendedByAdmin = projectInstance.RecommendedByAdmin;

            dto.ApprovedByCurator = projectInstance.ApprovedByCurator;
            dto.ApprovedByProgramHead = projectInstance.SentToCustomer;

            dto.IsCandidateForPublishing = projectInstance.IsCandidateForPublishing;

            dto.Showcases = new ProjectInstanceResultShowcasesDTO()
            {
                EducationalProgramShowcase = projectInstance.SelectedShowcases.HasFlag(ShowcaseType.EducationalProgramShowcase),
                DigitalChairShowcase = projectInstance.SelectedShowcases.HasFlag(ShowcaseType.DigitalChairShowcase),
                UnivercityShowcase = projectInstance.SelectedShowcases.HasFlag(ShowcaseType.UnivercityShowcase),
                ExamplesShowcase = projectInstance.SelectedShowcases.HasFlag(ShowcaseType.ExamplesShowcase),
                ForStudentsShowcase = projectInstance.SelectedShowcases.HasFlag(ShowcaseType.ForStudentsShowcase),
            };

            var industryExperts = await dbContext.ProjectInstanceResultExperts
                .Where(x => x.InstanceId == projectInstance.Id)
                .OrderBy(x => x.OrganizationName)
                .ToArrayAsync(cancellationToken);

            dto.IndustryExperts = industryExperts.Select(x => new ProjectInstanceResultIndustryExpertDTO()
            {
                Id = x.Id,
                PersonName = x.Fullname,
                OrganizationName = x.OrganizationName,
                JobPosition = x.Position,
                Feedback = x.Feedback,
            });

            var pubDate = projectInstance.Publication?.PublishedAt;

            dto.Attachments = documents
                .Where(x => !excludeIds.Contains(x.Id) && x.IsFile)
                .OrderBy(x => x.CreatedAt)
                .Select(doc => new FileWithTitleDTO(doc.Id.Value, !pubDate.HasValue || pubDate.Value < doc.CreatedAt, doc.Title)
                {
                    Type = Path.GetExtension(doc.Filename),
                });

            dto.Links = documents
                .Where(x => !excludeIds.Contains(x.Id) && x.IsLink)
                .OrderBy(x => x.CreatedAt)
                .Select(doc => new LinkWithTitleDTO(doc.Id.Value, !pubDate.HasValue || pubDate.Value < doc.CreatedAt, doc.Link!, doc.Title));

            bool isOnlyProgramHead = projectInstance.IsUserTheMainProgramHead(user.Guid) && !projectInstance.IsUserTheMainCurator(user.Guid);

            bool canSave = user.IsAdmin ||
                projectInstance.IsUserTheMainCurator(user.Guid) ||
                projectInstance.IsUserTheMainProgramHead(user.Guid) && projectInstance.Completed ||
                projectInstance.IsUserTheTeamLeader(user.Guid) ||
                projectInstance.IsUserTheAdministrator(user.Guid);

            bool canCurrentUserChangeIsCandidateForPublishing =
                user.IsAdmin ||
                projectInstance.IsUserTheMainCurator(user.Guid) ||
                projectInstance.IsUserTheMainProgramHead(user.Guid) && projectInstance.Completed ||
                projectInstance.IsUserTheTeamLeader(user.Guid) ||
                projectInstance.IsUserTheAdministrator(user.Guid);

            bool canSendForApproval = false;
            bool published = dto.Customer.Publish.HasValue && dto.Customer.Publish.Value || projectInstance.AutoPublished;

            if (user.IsAdmin)
            {
                canCurrentUserChangeIsCandidateForPublishing = true;
                canSave = true;
                canSendForApproval = true;
            }
            else if (projectInstance.IsUserTheMainProgramHead(user.Guid) && projectInstance.IsUserTheMainCurator(user.Guid))
            {
                canCurrentUserChangeIsCandidateForPublishing = projectInstance.CanProgramHeadChangeIsCandidateForPublishingProperty;
                canSave = true;
                canSendForApproval = true;
            }
            else if (projectInstance.IsUserTheMainProgramHead(user.Guid))
            {
                canCurrentUserChangeIsCandidateForPublishing = projectInstance.CanProgramHeadChangeIsCandidateForPublishingProperty && projectInstance.Completed;
                canSave = projectInstance.Completed;
                canSendForApproval = true;
            }
            else if (projectInstance.IsUserTheMainCurator(user.Guid))
            {
                canCurrentUserChangeIsCandidateForPublishing = !published && !projectInstance.SentToCustomer && !projectInstance.ApprovedByCurator && projectInstance.CanCuratorChangeIsCandidateForPublishingProperty;
                canSave = !published && !projectInstance.SentToCustomer && !projectInstance.ApprovedByCurator;
                canSendForApproval = !published && !projectInstance.SentToCustomer && !projectInstance.ApprovedByCurator && projectInstance.IsItPossibleToApproveSite();
            }
            else if (projectInstance.IsUserTheTeamLeader(user.Guid) || projectInstance.IsUserTheAdministrator(user.Guid))
            {
                canCurrentUserChangeIsCandidateForPublishing = !published && !projectInstance.SentToCustomer && !projectInstance.ApprovedByCurator && !projectInstance.Completed && projectInstance.CanStudentChangeIsCandidateForPublishingProperty;
                canSave = !published && !projectInstance.SentToCustomer && !projectInstance.ApprovedByCurator && !projectInstance.Completed;
                canSendForApproval = false;
            }

            dto.Status = projectInstance.GetSitePublishingStage();

            dto.Permissions = new ProjectInstanceResultPermissionsDTO()
            {
                CanSave = canSave,
                CanSaveDocuments = (user.IsAdmin || projectInstance.IsUserAParticipant(user.Guid) || projectInstance.IsUserACurator(user.Guid)) && !dto.IsExamSheetClosed,
                CanChangeIsCandidateForPublishing = canCurrentUserChangeIsCandidateForPublishing,
                CanSendForApproval = canSendForApproval,
            };

            return Result.Success(dto);
        }

        private async Task<ProjectInstanceResultCustomerDTO> GetCustomerDTO(ProjectInstance projectInstance, CancellationToken cancellationToken)
        {
            var dto = new ProjectInstanceResultCustomerDTO()
            {
                OrganizationName = projectInstance.Project.CustomerOrganizationTitle.Value,
            };

            if (!string.IsNullOrEmpty(projectInstance.Project.CustomerPersonName))
            {
                dto.PersonName = projectInstance.Project.CustomerPersonName;
            }

            var customerFeedback = await dbContext.ProjectInstanceExternalFeedbacks
                .AsNoTracking()
                .Where(x => x.InstanceId == projectInstance.Id)
                .Where(x => x.Role == "customer")
                .FirstOrDefaultAsync(cancellationToken);

            if (customerFeedback is not null)
            {
                dto.OrganizationLogoUrl = customerFeedback.OrganizationLogoUrl;
                dto.PersonName = customerFeedback.PersonName;
                dto.JobPosition = customerFeedback.JobPosition;
                dto.Feedback = customerFeedback.Feedback;
            }

            if (projectInstance.PermissionToPublish is not null)
            {
                dto.Publish = projectInstance.PermissionToPublish.Publish;
                dto.PublishComment = projectInstance.PermissionToPublish.Comment;
            }

            return dto;
        }

        private async Task<List<ProjectInstanceResultExpertDTO>> GetExpertsDTO(ProjectInstance projectInstance, CancellationToken cancellationToken)
        {
            var dtos = new List<ProjectInstanceResultExpertDTO>();

            var experts = projectInstance.Experts;

            var expertFeedbacks = await dbContext.ProjectInstanceExternalFeedbacks
                .AsNoTracking()
                .Where(x => x.InstanceId == projectInstance.Id)
                .Where(x => x.Role == "expert")
                .ToArrayAsync(cancellationToken);

            foreach (var expert in experts)
            {
                var person = await expert.GetPersonAsync(cancellationToken);

                var dto = new ProjectInstanceResultExpertDTO()
                {
                    OrganizationName = expert.OrganizationName,
                    PersonName = person.FullName,
                };

                var expertFeedback = expertFeedbacks
                    .Where(x => x.PersonId == expert.PersonId)
                    .SingleOrDefault();

                if (expertFeedback is not null)
                {
                    dto.OrganizationLogoUrl = expertFeedback.OrganizationLogoUrl;
                    dto.PersonName = expertFeedback.PersonName;
                    dto.JobPosition = expertFeedback.JobPosition;
                    dto.Feedback = expertFeedback.Feedback;
                }

                dtos.Add(dto);
            }

            return dtos;
        }
    }
}
