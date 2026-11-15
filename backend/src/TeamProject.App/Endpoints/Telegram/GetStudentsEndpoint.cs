using Microsoft.AspNetCore.Mvc;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.Telegram
{
    public class GetStudentsEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/telegram/projects/{instanceId}/students", HandleAsync)
                .AllowAnonymous()
                .Produces(StatusCodes.Status200OK, typeof(IEnumerable<StudentForTheBotDTO>));
        }

        private record StudentForTheBotDTO(UserGuid UserId, string Fullname);

        private static async Task<IResult> HandleAsync(
            [FromRoute] InstanceId instanceId,
            ICoreDbContext dbContext,
            CancellationToken cancellationToken)
        {
            var instance = await dbContext.GetProjectInstanceByIdAsync(instanceId, cancellationToken);

            if (instance is not null)
            {
                var students = new List<StudentForTheBotDTO>();

                foreach (var participant in instance.GetParticipants())
                {
                    var person = await participant.GetPersonAsync(cancellationToken);

                    if (person is not null)
                    {
                        students.Add(new StudentForTheBotDTO(person.Guid, person.FullName));
                    }

                }

                return Results.Ok(students);
            }
            return Results.NotFound();
        }
    }
}
