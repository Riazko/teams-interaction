using TeamProject.Domain.ValueObjects.User;
using TeamProject.Integrations.Users.Contract;
using TeamProject.Modules.Teachers.Contract;
using TeamProject.Shared;

namespace TeamProject.Presentation.WebApi.Endpoints.Testing
{
    internal class GetTeacherEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/tests/teachers/{teacherKey}", HandleAsync)
                .RequireAuthorization()
                .WithTags("tests");
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] TeacherKey teacherKey,
            IAuthenticatedUser user,
            IGrainFactory grainFactory,
            IUserService userService,
            CancellationToken cancellationToken)
        {
            if (!user.GetOriginalUser().IsAdmin)
            {
                return Results.Forbid();
            }

            var teacherGrain = grainFactory.GetGrain<ITeacherGrain>(teacherKey.Value);

            var teacher = await teacherGrain.GetAsync(cancellationToken);

            var teacherUser = teacher.UserId is not null
                ? await userService.GetUserByIdAsync(teacher.UserId.ToString(), cancellationToken)
                : null;

            var dto = new
            {
                Teacher = teacher,
                User = teacherUser,
            };

            return Results.Ok(dto);
        }
    }
}
