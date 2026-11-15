using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.EduProgram;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Student;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.Feedbacks
{
    public class GetFeedbacksForProjectEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/workspaces/{instanceId}/feedbacks/all", HandleAsync)
                .RequireAuthorization()
                .WithSummary("Получить все отзывы о проекте")
                .WithTags("workspaces")
                .Produces(StatusCodes.Status200OK);
        }

        private const string CUSTOMER_DISPLAY_VALUE = "Заказчик";
        private const string EXPERT_DISPLAY_VALUE = "Эксперт";

        private static async Task<IResult> HandleAsync(
           [FromRoute] InstanceId instanceId,
           TeamProjectDbContext dbContext,
           IAuthenticatedUser user,
           CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(instanceId, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            var canView = user.IsReader || projectInstance.HasPermissionToView(user);

            if (!canView)
            {
                return Results.Forbid();
            }

            var isUserAStudent = projectInstance.IsUserAParticipant(user.Guid);

            var students = projectInstance.GetParticipants();

            var studentId = students.Where(x => x.UserGuid == user.Guid).Select(x => x.StudentId);

            var feedbacksForProject = await dbContext.ProjectInstanceProtectionFeedbacks
                .AsNoTracking()
                .Where(x => x.InstanceId == instanceId)
                .ToListAsync(cancellationToken);

            var feedbacksForStudents = await dbContext.ProjectInstanceFeedbacksForStudents
                .AsNoTracking()
                .Where(x => x.InstanceId == instanceId)
                .Where(x => x.AuthorRoleId == UserRoleInProject.Customer || x.AuthorRoleId == UserRoleInProject.Expert)
                .ToListAsync(cancellationToken);

            var customerDto = new AuthorDto(CUSTOMER_DISPLAY_VALUE, projectInstance.Project.CustomerPersonName!, projectInstance.Project.CustomerOrganizationTitle.Value);
            var customerFeedback = feedbacksForProject
                .Where(x => x.RoleId == UserRoleInProject.Customer)
                .FirstOrDefault();

            var projectFeedbacksDto = new List<ProjectFeedbackDto>(projectInstance.Experts.Count + 1)
            {
                new (customerDto, customerFeedback?.Feedback, customerFeedback?.Stars, customerFeedback?.Score),
            };

            foreach (var expert in projectInstance.Experts)
            {
                var expertUser = await expert.GetPersonAsync(cancellationToken);

                var authorDto = new AuthorDto(EXPERT_DISPLAY_VALUE, expertUser.FullName, expert.OrganizationName);

                var fb = feedbacksForProject
                    .Where(x => x.RoleId == UserRoleInProject.Expert)
                    .Where(x => x.CreatorId.Value == expert.PersonId)
                    .FirstOrDefault();

                projectFeedbacksDto.Add(new ProjectFeedbackDto(authorDto, fb?.Feedback, fb?.Stars, fb?.Score));
            }

            var thematicGroupsDto = await MapTGs(user, isUserAStudent, projectInstance, feedbacksForStudents);

            var dto = new GetFeedbacksForProjectResponse(projectFeedbacksDto.OrderBy(x => x.Author.Role == CUSTOMER_DISPLAY_VALUE ? 1 : 2).ThenBy(x => x.Author.PersonName), thematicGroupsDto);

            return Results.Ok(dto);
        }

        private static async Task<ThematicGroupsDto> MapTGs(
            IAuthenticatedUser user,
            bool isUserAStudent,
            ProjectInstance projectInstance,
            IEnumerable<ProjectInstanceFeedbackForStudent> feedbacksForStudents)
        {
            var mainThematicGroup = await MapTG(user, isUserAStudent, projectInstance, projectInstance.ThematicGroups.Main, feedbacksForStudents);

            var additionalThematicGroups = new List<ThematicGroupDto>();

            foreach (var tg in projectInstance.ThematicGroups.Additional)
            {
                await MapTG(user, isUserAStudent, projectInstance, tg, feedbacksForStudents);
            }

            return new ThematicGroupsDto(mainThematicGroup, additionalThematicGroups);
        }

        private static async Task<ThematicGroupDto> MapTG(
            IAuthenticatedUser user,
            bool isUserAStudent,
            ProjectInstance projectInstance,
            ProjectInstance.ProjectInstanceThematicGroup tg,
            IEnumerable<ProjectInstanceFeedbackForStudent> feedbacksForStudents)
        {
            var students = new List<StudentDto>();

            foreach (var student in tg.Students)
            {
                if (!isUserAStudent || student.UserGuid == user.Guid)
                {
                    students.Add(await MapStudent(projectInstance, feedbacksForStudents, student));
                }
            }

            return new ThematicGroupDto(tg.Program.Code, tg.Program.Title, students);
        }

        private static async Task<StudentDto> MapStudent(
            ProjectInstance projectInstance,
            IEnumerable<ProjectInstanceFeedbackForStudent> feedbacksForStudents,
            Participant student)
        {
            var customer = new AuthorDto(CUSTOMER_DISPLAY_VALUE, projectInstance.Project.CustomerPersonName!, projectInstance.Project.CustomerOrganizationTitle.Value);

            var customerFeedback = feedbacksForStudents
                .Where(x => x.StudentId == student.StudentId)
                .Where(x => x.AuthorRoleId == UserRoleInProject.Customer)
                .FirstOrDefault();

            var feedbacksDto = new List<StudentFeedbackDto>()
            {
                new(customer, customerFeedback?.Feedback, customerFeedback?.Stars, customerFeedback?.EmploymentPotential.GetTitle()),
            };

            foreach (var expert in projectInstance.Experts)
            {
                var expertUser = await expert.GetPersonAsync();

                var author = new AuthorDto(EXPERT_DISPLAY_VALUE, expertUser.FullName, expert.OrganizationName);

                var expertUserGuid = new UserGuid(expert.PersonId);

                var feedback = feedbacksForStudents
                    .Where(x => x.StudentId == student.StudentId)
                    .Where(x => x.AuthorRoleId == UserRoleInProject.Expert)
                    .Where(x => x.CreatorId == expertUserGuid)
                    .FirstOrDefault();

                feedbacksDto.Add(new StudentFeedbackDto(author, feedback?.Feedback, feedback?.Stars, feedback?.EmploymentPotential.GetTitle()));
            }

            var stars = feedbacksDto
                .Where(x => x.Stars.HasValue)
                .Select(x => x.Stars!.Value);

            var avgScore = stars.Any() ? (int)Math.Round(stars.Average(), MidpointRounding.AwayFromZero) : 0;

            var studentUser = await student.GetPersonAsync();

            return new StudentDto(student.StudentId, studentUser.FullName, student.GroupName, student.Role, feedbacksDto.OrderBy(x => x.Author.Role == CUSTOMER_DISPLAY_VALUE ? 1 : 2).ThenBy(x => x.Author.PersonName), avgScore);
        }

        private record ProjectFeedbackDto(AuthorDto Author, string? Feedback, int? Stars, int? Score);
        private record StudentFeedbackDto(AuthorDto Author, string? Feedback, int? Stars, string? EmploymentPotential);
        private record AuthorDto(string Role, string PersonName, string? Organization);
        private record StudentDto(StudentId StudentId, string PersonName, string GroupName, string? Role, IEnumerable<StudentFeedbackDto> Feedbacks, int AverageScore);
        private record ThematicGroupDto(ProgramCode ProgramCode, string ProgramTitle, IEnumerable<StudentDto> Students);
        private record ThematicGroupsDto(ThematicGroupDto Main, IEnumerable<ThematicGroupDto> Additional);
        private record GetFeedbacksForProjectResponse(IEnumerable<ProjectFeedbackDto> Feedbacks, ThematicGroupsDto ThematicGroups);
    }
}
