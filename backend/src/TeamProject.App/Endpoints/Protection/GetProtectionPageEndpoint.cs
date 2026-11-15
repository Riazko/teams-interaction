using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamProject.App.DTO.Outgoing.Shared;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.Protection
{
    public class GetProtectionPageEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/workspaces/{id}/protection/summary", HandleAsync)
                .RequireAuthorization()
                .WithTags("workspaces")
                .WithSummary("Получить данные для страницы о защите проекта")
                .Produces(StatusCodes.Status204NoContent);
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] InstanceId id,
            IAuthenticatedUser user,
            TeamProjectDbContext dbContext,
            CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(id, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            var isCustomer = projectInstance.IsUserTheCustomer(user.Guid);
            var isExpert = projectInstance.IsUserAnExpert(user.Guid);

            var canView = isCustomer || isExpert;

            if (!canView)
            {
                return Results.Forbid();
            }

            var protectionFeedback = await dbContext.ProjectInstanceProtectionFeedbacks
                .AsNoTracking()
                .Where(x => x.InstanceId == id)
                .Where(x => x.CreatorId == user.Guid)
                .SingleOrDefaultAsync(cancellationToken);

            var studentFeedbacks = await dbContext.ProjectInstanceFeedbacksForStudents
                .AsNoTracking()
                .Where(x => x.InstanceId == id)
                .Where(x => x.CreatorId == user.Guid)
                .ToListAsync(cancellationToken);

            var dto = new GetProtectionPageResponse()
            {
                YourRole = isCustomer ? "customer" : "expert",
                TeamNumber = projectInstance.Number.Value,
                Project = new ProjectDTO()
                {
                    Title = projectInstance.Project.Title,
                    Description = projectInstance.Project.Description,
                    Goal = projectInstance.Project.Goal,
                    Criteria = projectInstance.Project.Criteria,
                    Result = projectInstance.Project.Result,
                },
                Iterations = await GetIterationsDTO(dbContext, projectInstance, cancellationToken),
                ResultDocuments = GetProjectResultDocuments(projectInstance),
                TeamScore = protectionFeedback?.Score,
                ThematicGroups = await GetThematicGroups(projectInstance, studentFeedbacks, cancellationToken),
                CanSave = true,
            };

            return Results.Ok(dto);
        }

        private static async Task<IEnumerable<IterationDTO>> GetIterationsDTO(TeamProjectDbContext dbContext, ProjectInstance projectInstance, CancellationToken cancellationToken)
        {
            List<IterationDTO> iterationDTOs = [];

            foreach (var iteration in projectInstance.Iterations)
            {
                IterationResultDTO? result = null;
                IEnumerable<FileDTO> files = [];
                IEnumerable<LinkDTO> links = [];

                if (iteration.PublishedAt.HasValue)
                {
                    var docMode = ProjectInstance.DocumentsGettingOptions.Recursive | ProjectInstance.DocumentsGettingOptions.ExcludeFolders;
                    var documents = projectInstance.GetDocumentsFromTheIterationResultFolder(iteration.Id, docMode);

                    files = documents
                        .Where(x => x.IsFile)
                        .Where(x => x.CreatedAt <= iteration.PublishedAt.Value)
                        .Select(x => new FileDTO(x.Id.Value, x.Title, x.Filename!));

                    links = documents
                        .Where(x => x.IsLink)
                        .Where(x => x.CreatedAt <= iteration.PublishedAt.Value)
                        .Select(x => new LinkDTO(x.Id.Value, x.Title, x.Link!));

                    CommentDTO? teamComment = null;

                    if ((iteration.PublisherId is not null) && !string.IsNullOrEmpty(iteration.PublishedComment))
                    {
                        var publisher = await iteration.GetPublisherAsync(cancellationToken);

                        teamComment = new CommentDTO(iteration.PublishedAt.Value, publisher.FullName, iteration.PublishedByRole, iteration.PublishedComment);
                    }

                    CommentDTO? customerComment = null;

                    var lastFeedback = await dbContext.IterationFeedbacks
                        .AsNoTracking()
                        .Where(x => x.IterationId == iteration.Id)
                        .OrderByDescending(x => x.CreatedAt)
                        .FirstOrDefaultAsync(cancellationToken);

                    if (lastFeedback is not null)
                    {
                        customerComment = new CommentDTO(lastFeedback.CreatedAt, lastFeedback.AuthorName, lastFeedback.AuthorRole, lastFeedback.Comment);
                    }

                    result = new IterationResultDTO()
                    {
                        Files = files,
                        Links = links,
                        TeamComment = teamComment,
                        CustomerComment = customerComment,
                    };
                }

                var iterationDTO = new IterationDTO()
                {
                    Id = iteration.Id.Value,
                    Title = iteration.Title,
                    LivePeriod = new DateRangeDTO(iteration.LivePeriod),
                    Result = result,
                };
                iterationDTOs.Add(iterationDTO);
            }

            return iterationDTOs;
        }

        private static ProjectResultDocumentsDTO GetProjectResultDocuments(ProjectInstance projectInstance)
        {
            FileDTO? reportDTO = null;
            FileDTO? presentationDTO = null;
            IEnumerable<FileDTO> files = [];
            IEnumerable<LinkDTO> links = [];

            var resultDocuments = projectInstance.GetDocumentsFromTheProjectResultFolder(ProjectInstance.DocumentsGettingOptions.Recursive | ProjectInstance.DocumentsGettingOptions.ExcludeFolders);

            if (projectInstance.Publication is not null)
            {
                files = resultDocuments
                    .Where(x => x.IsFile)
                    .Where(x => x.CreatedAt <= projectInstance.Publication.PublishedAt)
                    .Where(x => !x.IsProjectResultReport)
                    .Where(x => !x.IsProjectResultPresentation)
                    .Select(x => new FileDTO(x.Id.Value, x.Title, x.Filename!));

                links = resultDocuments
                    .Where(x => x.IsLink)
                    .Where(x => x.CreatedAt <= projectInstance.Publication.PublishedAt)
                    .Where(x => !x.IsProjectResultReport)
                    .Where(x => !x.IsProjectResultPresentation)
                    .Select(x => new LinkDTO(x.Id.Value, x.Title, x.Link!));
            }

            if (projectInstance.HasProjectReport())
            {
                var report = projectInstance.GetProjectReport();
                reportDTO = new FileDTO(report.Id.Value, report.Title, report.Filename!);
            }

            if (projectInstance.HasProjectPresentation())
            {
                var presentation = projectInstance.GetProjectPresentation();
                presentationDTO = new FileDTO(presentation.Id.Value, presentation.Title, presentation.Filename!);
            }

            return new ProjectResultDocumentsDTO()
            {
                Report = reportDTO,
                Presentation = presentationDTO,
                Files = files,
                Links = links,
            };
        }

        private static async Task<IEnumerable<ThematicGroupDTO>> GetThematicGroups(
            ProjectInstance projectInstance,
            IEnumerable<ProjectInstanceFeedbackForStudent> studentFeedbacks,
            CancellationToken cancellationToken = default)
        {
            List<ThematicGroupDTO> thematicGroupDTOs = [];

            var mainEduProgramDTO = new EduProgramDTO(projectInstance.ThematicGroups.Main.Program.Code.Value, projectInstance.ThematicGroups.Main.Program.Title);

            var mainStudents = await Task.WhenAll(projectInstance.ThematicGroups.Main.Students.Select(async participant =>
            {
                var person = await participant.GetPersonAsync(cancellationToken);
                
                var feedback = studentFeedbacks.SingleOrDefault(x => x.StudentId == participant.StudentId);

                return new StudentDTO(participant.StudentId.Value, person.FullName, participant.GroupName, participant.Role, feedback?.Stars ?? 0, !string.IsNullOrEmpty(feedback?.Feedback));
            }));

            thematicGroupDTOs.Add(new ThematicGroupDTO(projectInstance.ThematicGroups.Main.Id.Value, mainEduProgramDTO, mainStudents));

            foreach (var tGroup in projectInstance.ThematicGroups.Additional)
            {
                var eduProgramDTO = new EduProgramDTO(tGroup.Program.Code.Value, tGroup.Program.Title);

                var students = await Task.WhenAll(tGroup.Students.Select(async participant =>
                {
                    var person = await participant.GetPersonAsync(cancellationToken);

                    var feedback = studentFeedbacks.SingleOrDefault(x => x.StudentId == participant.StudentId);

                    return new StudentDTO(participant.StudentId.Value, person.FullName, participant.GroupName, participant.Role, feedback?.Stars ?? 0, !string.IsNullOrEmpty(feedback?.Feedback));
                }));

                thematicGroupDTOs.Add(new ThematicGroupDTO(tGroup.Id.Value, eduProgramDTO, students));
            }

            return thematicGroupDTOs;
        }

        private class GetProtectionPageResponse
        {
            public string YourRole { get; set; } = null!;
            public int TeamNumber { get; set; }
            public ProjectDTO Project { get; set; } = null!;
            public IEnumerable<IterationDTO> Iterations { get; set; } = null!;
            public ProjectResultDocumentsDTO ResultDocuments { get; set; } = null!;
            public int? TeamScore { get; set; }
            public IEnumerable<ThematicGroupDTO> ThematicGroups { get; set; } = null!;
            public bool CanSave { get; set; }
        }

        private class ProjectDTO
        {
            public string? Title { get; set; }
            public string? Description { get; set; }
            public string? Goal { get; set; }
            public string? Criteria { get; set; }
            public string? Result { get; set; }
        }

        private class IterationDTO
        {
            public int Id { get; set; }
            public string? Title { get; set; }
            public DateRangeDTO LivePeriod { get; set; } = null!;
            public IterationResultDTO? Result { get; set; }
        }

        private record IterationResultDTO
        {
            public IEnumerable<FileDTO> Files { get; init; } = null!;
            public IEnumerable<LinkDTO> Links { get; init; } = null!;
            public CommentDTO? TeamComment { get; init; } = null!;
            public CommentDTO? CustomerComment { get; init; }
        }

        private record ProjectResultDocumentsDTO
        {
            public FileDTO? Report { get; init; }
            public FileDTO? Presentation { get; init; }
            public IEnumerable<FileDTO> Files { get; init; } = null!;
            public IEnumerable<LinkDTO> Links { get; init; } = null!;
        }

        private record FileDTO(Guid Id, string Title, string Filename);
        private record LinkDTO(Guid Id, string Title, string Url);

        private record CommentDTO(DateTime CreatedAt, string AuthorName, string? AuthorRole, string Comment);

        private record EduProgramDTO(string Code, string Title);

        private record ThematicGroupDTO(int Id, EduProgramDTO EduProgram, IEnumerable<StudentDTO> Students);

        private record StudentDTO(string Id, string Name, string GroupName, string? Role, int Stars, bool HasFeedback);
    }
}
