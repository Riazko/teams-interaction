using Microsoft.AspNetCore.Mvc;
using TeamProject.App.DTO.Outgoing.Person;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Modules.Users.Contract.Models;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.Workspaces.Widgets
{
    internal class GetTeamWidgetEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/workspaces/{instanceId}/widgets/team", HandleAsync)
                .RequireAuthorization()
                .WithTags("workspaces")
                .WithSummary("Получение данных для виджета \"Команда\"")
                .Produces(StatusCodes.Status200OK, typeof(GetTeamWidgetResponse));
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] InstanceId instanceId,
            IAuthenticatedUser user,
            ICoreDbContext dbContext,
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

            var participants = projectInstance.GetParticipants();

            PersonDTO? mainCuratorDto = null;
            PersonDTO? teamLeaderDto = null;
            PersonDTO? teamAdminDto = null;

            if (projectInstance.ThematicGroups.Main.CuratorId is not null)
            {
                var curator = await projectInstance.ThematicGroups.Main.GetCuratorAsync(cancellationToken);

                mainCuratorDto = MapUser(curator);
            }

            var additionalCuratorsDto = new List<PersonDTO>();

            foreach (var thematicGroup in projectInstance.ThematicGroups.Additional)
            {
                if (thematicGroup.CuratorId is not null)
                {
                    var curator = await thematicGroup.GetCuratorAsync(cancellationToken);

                    additionalCuratorsDto.Add(MapUser(curator));
                }
            }

            var teamLeader = participants.FirstOrDefault(x => x.IsTeamLeader());

            if (teamLeader is not null)
            {
                var person = await teamLeader.GetPersonAsync(cancellationToken);

                teamLeaderDto = MapUser(person);
            }

            var teamAdmin = participants.FirstOrDefault(x => x.IsTeamAdmin());

            if (teamAdmin is not null)
            {
                var person = await teamAdmin.GetPersonAsync(cancellationToken);

                teamAdminDto = MapUser(person);
            }

            var mapStudentTasks = participants
                .Where(x => !x.IsTeamAdmin() && !x.IsTeamLeader())
                .Select(async student =>
                {
                    var person = await student.GetPersonAsync(cancellationToken);

                    return MapUser(person);
                });

            var studentsDto = await Task.WhenAll(mapStudentTasks);

            var dto = new GetTeamWidgetResponse()
            {
                MainCurator = mainCuratorDto,
                AdditionalCurators = additionalCuratorsDto,
                TeamLeader = teamLeaderDto,
                Administrator = teamAdminDto,
                Students = studentsDto.OrderBy(participant => participant.Fullname),
            };

            return Results.Ok(dto);
        }

        private static PersonDTO MapUser(IPersonDetails person) => new(person.Guid, person.FullName, person.AvatarUrl?.ToString());

        /// <summary>
        /// Данные для виджета "Команда" страницы "О проекте"
        /// </summary>
        private record GetTeamWidgetResponse
        {
            /// <summary>
            /// Куратор по основной образовательной программе
            /// </summary>
            public PersonDTO? MainCurator { get; init; }

            /// <summary>
            /// Кураторы по дополнительным образовательным программам
            /// </summary>
            public IEnumerable<PersonDTO> AdditionalCurators { get; init; } = null!;

            /// <summary>
            /// Руководитель проекта (от студентов)
            /// </summary>
            public PersonDTO? TeamLeader { get; init; }

            /// <summary>
            /// Администратор (от студентов)
            /// </summary>
            public PersonDTO? Administrator { get; init; }

            /// <summary>
            /// Студенты (за исключением выполняющих роль руководителя проекта и администратора)
            /// </summary>
            public IEnumerable<PersonDTO> Students { get; init; } = null!;
        }
    }
}
