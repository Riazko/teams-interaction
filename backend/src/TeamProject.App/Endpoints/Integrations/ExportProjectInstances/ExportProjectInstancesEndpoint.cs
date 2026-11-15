using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamProject.App.Endpoints.Integrations.ExportProjectInstances.DTO;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.App.Repositories;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.Shared.Exceptions;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Projects.Contract;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.Integrations.ExportProjectInstances
{
    internal class ExportProjectInstancesEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/integrations/projects/{projectId}/instances", HandleAsync)
                .AllowAnonymous()
                .WithTags("integrations")
                .Produces(StatusCodes.Status200OK, typeof(IEnumerable<ExportProjectInstanceDTO>));
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] ProjectId projectId,
            TeamProjectDbContext dbContext,
            IProjectsModuleAPI projectsModule,
            ITaskRepository taskRepository,
            CancellationToken cancellationToken)
        {
            if (!(await DoesProjectExist(projectsModule, projectId, cancellationToken)))
            {
                return Results.NotFound();
            }

            var projectInstances = await dbContext.GetProjectInstancesByProjectIdAsync(projectId, cancellationToken);

            var dto = new List<ExportProjectInstanceDTO>();

            foreach (var projectInstance in projectInstances)
            {
                dto.Add(await GetInstanceDTO(dbContext, projectInstance, taskRepository, cancellationToken));
            }

            return Results.Ok(dto);
        }

        private static async Task<bool> DoesProjectExist(IProjectsModuleAPI projectsModule, ProjectId projectId, CancellationToken cancellationToken)
        {
            try
            {
                _ = await projectsModule.GetProjectAsync(projectId, cancellationToken);
                return true;
            }
            catch (EntityDoesNotExistException)
            {
                return false;
            }
        }

        private static async Task<ExportProjectInstanceDTO> GetInstanceDTO(
            TeamProjectDbContext dbContext,
            ProjectInstance projectInstance,
            ITaskRepository taskRepository,
            CancellationToken cancellationToken)
        {
            var feedbacksForStudents = await dbContext.ProjectInstanceFeedbacksForStudents
                .AsNoTracking()
                .Where(x => x.InstanceId == projectInstance.Id)
                .ToListAsync(cancellationToken);

            ExportProjectInstanceStudent? teamHead = null;

            var students = new List<ExportProjectInstanceStudent>();

            foreach (var student in projectInstance.GetParticipants())
            {
                var user = await student.GetPersonAsync(cancellationToken);

                List<ExportProjectInstanceFeedbackForStudentDTO> feedbackDTOs = [];

                foreach (var feedback in feedbacksForStudents.Where(x => x.StudentId == student.StudentId))
                {
                    var authorUser = await feedback.GetCreatorAsync(cancellationToken);
                    var authorRole = feedback.AuthorRoleId switch
                    {
                        UserRoleInProject.Customer => "customer",
                        UserRoleInProject.Expert => "expert",
                        _ => null,
                    };

                    if (authorRole is null)
                    {
                        continue;
                    }

                    var feedbackDTO = new ExportProjectInstanceFeedbackForStudentDTO(authorUser.FullName, authorRole)
                    {
                        Stars = feedback.Stars,
                        Feedback = feedback.Feedback,
                        EmploymentPotential = (int)feedback.EmploymentPotential,
                    };

                    feedbackDTOs.Add(feedbackDTO);
                }

                var studentDTO = new ExportProjectInstanceStudent(user.Guid, user.FullName, student.GroupName)
                {
                    CompetencyBasedRole = student.CompetencyBasedRole,
                    Feedbacks = feedbackDTOs,
                };

                if (student.IsTeamLeader())
                {
                    teamHead = studentDTO;
                }
                else
                {
                    students.Add(studentDTO);
                }
            }

            var tasks = await taskRepository.GetByIterationIdAsync(projectInstance.Iterations.Select(x => x.Id), cancellationToken);

            var onApproval = projectInstance.PermissionToPublish is null && projectInstance.SentToCustomer;

            var dto = new ExportProjectInstanceDTO(projectInstance.Id, projectInstance.Number)
            {
                Iterations = await GetProjectInstanceIterations(dbContext, projectInstance, tasks, cancellationToken),
                Students = students,
                TeamLeader = teamHead,
                Published = await GetProjectInstancePublished(projectInstance),
                OnApproval = onApproval,
                CustomerApprovalResult = projectInstance.PermissionToPublish?.Publish,
                FeedbacksForTeam = await GetProjectInstanceFeedbacksForTeam(dbContext, projectInstance, cancellationToken),
            };

            if (projectInstance.ThematicGroups.Main.CuratorId is not null)
            {
                var mainCuratorUser = await projectInstance.ThematicGroups.Main.GetCuratorAsync(cancellationToken);

                dto.Curator = new ExportProjectInstancePersonDTO(mainCuratorUser.Guid, mainCuratorUser.FullName);
            }

            return dto;
        }

        private static async Task<IEnumerable<ExportProjectInstanceIterationDTO>> GetProjectInstanceIterations(
            TeamProjectDbContext dbContext,
            ProjectInstance projectInstance,
            IEnumerable<TaskEntity> tasks,
            CancellationToken cancellationToken)
        {
            var dtoIterations = new List<ExportProjectInstanceIterationDTO>();

            foreach (var iteration in projectInstance.Iterations)
            {
                var comments = await dbContext.IterationFeedbacks
                    .AsNoTracking()
                    .Where(x => x.IterationId == iteration.Id)
                    .OrderBy(x => x.CreatedAt)
                    .ToArrayAsync(cancellationToken);

                var dtoComments = comments.Select(x => new ExportProjectInstanceFeedbackDTO(x.Id, x.Comment, x.CreatedAt, x.AuthorName, x.AuthorRole));

                var dtoTasks = tasks
                    .Where(x => x.IterationId == iteration.Id)
                    .Select(x => new ExportProjectInstanceTaskDTO(x.Id, x.Title, x.Deadline));

                var dtoIteration = new ExportProjectInstanceIterationDTO(iteration.Id, iteration.Title, iteration.Description, iteration.LivePeriod)
                {
                    Published = await GetIterationPublished(projectInstance, iteration),
                    Tasks = dtoTasks,
                    Comments = dtoComments,
                };

                dtoIterations.Add(dtoIteration);
            }

            return dtoIterations;
        }

        private static async Task<ExportProjectInstancePublishedDTO?> GetIterationPublished(ProjectInstance projectInstance, Iteration iteration)
        {
            if (iteration.PublisherId is not null && iteration.PublishedAt.HasValue)
            {
                var publisher = await iteration.GetPublisherAsync();

                var dtoPublisher = new ExportProjectInstancePublishedDTO.PublisherDTO(iteration.PublisherId, publisher.FullName, iteration.PublishedByRole ?? string.Empty);

                var dtoPublication = new ExportProjectInstancePublishedDTO(iteration.PublishedAt.Value, dtoPublisher, iteration.PublishedComment ?? string.Empty)
                {
                    Documents = projectInstance.GetDocumentsFromTheIterationResultFolder(iteration.Id, ProjectInstance.DocumentsGettingOptions.Recursive)
                        .Where(doc => doc.CreatedAt <= iteration.PublishedAt.Value)
                        .Select(doc => new ExportProjectInstanceDocumentDTO(doc.Id, doc.Title, doc.Filename ?? "unknown", doc.IsDirectory, doc.ParentId, doc.Link)),
                };

                return dtoPublication;
            }

            return null;
        }

        private static async Task<ExportProjectInstancePublishedDTO?> GetProjectInstancePublished(ProjectInstance instance)
        {
            if (instance.Publication is not null)
            {
                var publisher = await instance.Publication.GetCreatorAsync();

                var publisherDTO = new ExportProjectInstancePublishedDTO.PublisherDTO(publisher.Guid, publisher.FullName, instance.Publication.Role ?? string.Empty);

                var publishedDTO = new ExportProjectInstancePublishedDTO(instance.Publication.PublishedAt, publisherDTO, instance.Publication.Comment ?? string.Empty)
                {
                    Documents = instance.GetDocumentsFromTheProjectResultFolder(ProjectInstance.DocumentsGettingOptions.Recursive)
                        .Where(doc => doc.CreatedAt <= instance.Publication.PublishedAt)
                        .Select(doc => new ExportProjectInstanceDocumentDTO(doc.Id, doc.Title, doc.Filename ?? "unknown", doc.IsDirectory, doc.ParentId, doc.Link)),
                };

                return publishedDTO;
            }

            return null;
        }

        private static async Task<IEnumerable<ExportProjectInstanceFeedbackForTeamDTO>> GetProjectInstanceFeedbacksForTeam(
            TeamProjectDbContext dbContext,
            ProjectInstance projectInstance,
            CancellationToken cancellationToken)
        {
            var feedbackDTOs = new List<ExportProjectInstanceFeedbackForTeamDTO>();

            var feedbacks = await dbContext.ProjectInstanceProtectionFeedbacks
                .AsNoTracking()
                .Where(x => x.InstanceId == projectInstance.Id)
                .ToListAsync(cancellationToken);

            foreach (var feedback in feedbacks)
            {
                var user = await feedback.GetCreatorAsync(cancellationToken);

                var role = feedback.RoleId switch
                {
                    UserRoleInProject.Customer => "customer",
                    UserRoleInProject.Expert => "expert",
                    _ => null,
                };

                if (role is null)
                {
                    continue;
                }

                var feedbackDTO = new ExportProjectInstanceFeedbackForTeamDTO(user.FullName, role)
                {
                    Score = feedback.Score,
                    Stars = feedback.Stars,
                    Feedback = feedback.Feedback,
                };

                feedbackDTOs.Add(feedbackDTO);
            }

            return feedbackDTOs;
        }
    }
}
