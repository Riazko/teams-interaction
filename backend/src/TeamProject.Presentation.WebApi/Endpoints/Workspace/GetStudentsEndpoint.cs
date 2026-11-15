using TeamProject.Core.Domain.DbContexts;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Student;
using TeamProject.Modules.Users.Contract;
using TeamProject.Shared;

namespace TeamProject.Presentation.WebApi.Endpoints.Workspace
{
    internal class GetStudentsEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            // используется для выбора исполнителя задачи
            builder
                .MapGet("/api/v2/workspaces/{instanceId}/students", HandleAsync)
                .RequireAuthorization()
                .WithTags("workspaces")
                .WithSummary("Получить студентов проекта")
                .Produces(StatusCodes.Status200OK, typeof(IEnumerable<GetStudentsResponseItem>));
        }

        private record GetStudentsResponseItem(StudentId Id, string Fullname);

        private static async Task<IResult> HandleAsync(
            [FromRoute] InstanceId instanceId,
            ICoreDbContext dbContext,
            IUsersModule usersModule,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(instanceId, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            if (!projectInstance.HasPermissionToView(user))
            {
                return Results.Forbid();
            }

            var mapTasks = projectInstance.GetParticipants().Select(async student =>
            {
                var person = await student.GetPersonAsync(cancellationToken);

                return new GetStudentsResponseItem(student.StudentId, person.FullName);
            });

            var dto = await Task.WhenAll(mapTasks);

            return Results.Ok(dto.OrderBy(x => x.Fullname));
        }
    }
}
