using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using TeamProject.Catalog.Contract.Models;
using TeamProject.Catalog.Contract.Queries;
using TeamProject.Catalog.Grains.Catalog;
using TeamProject.Catalog.Helpers;
using TeamProject.Catalog.Serializers;
using TeamProject.Collections.Querying.Models;
using TeamProject.Collections.Querying.Parsing;
using TeamProject.Core.Domain.Auth;
using TeamProject.Domain.ValueObjects.Period;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Modules.LowLevel.Contract;
using TeamProject.Modules.Users.Contract;
using TeamProject.Shared;

namespace TeamProject.Catalog.Endpoints
{
    internal class GetCatalogEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/catalog", HandleAsync)
                .RequireAuthorization()
                .WithSummary("Получить каталог экземпляров проектов")
                .WithTags("catalog")
                .Produces(StatusCodes.Status200OK, typeof(IEnumerable<CatalogItemDto>));
        }

        private static readonly IEnumerable<SortByField> defaultOrdering = [
            new SortByField("title"),
            new SortByField("instanceNumber"),
        ];

        private static async Task<IResult> HandleAsync(
            [FromQuery(Name = "year")] EduYear eduYear,
            [FromQuery(Name = "semester")] EduTerm eduTerm,
            [FromQuery(Name = "status")] string? projectInstanceStatus,
            [FromQuery(Name = "members")] string? numberOfStudents,
            [FromQuery(Name = "iterations")] string? numberOfIterations,
            [FromQuery(Name = "without-curator")] string? hasNoCurator,
            [FromQuery(Name = "external-curator")] string? hasExternalCurator,
            [FromQuery(Name = "i-am-a-curator")] string? iAmACurator,
            [FromQuery(Name = "programs")] string? programIds,
            [FromQuery(Name = "search")] string? searchQuery,
            [FromQuery(Name = "$orderBy")] string? orderByDirty,
            [FromQuery(Name = "page")] int? pageNumber,
            [FromQuery(Name = "size")] int? pageSize,
            IAuthenticatedUser user,
            IUsersModule usersModule,
            ILowLevelModuleAPI lowLevelModule,
            IGrainFactory grainFactory,
            CancellationToken cancellationToken)
        {
            string? curatorFullNameFilter = null;

            if (RequestParser.ParseBooleanFilter(iAmACurator))
            {
                var person = await usersModule
                    .GetPerson(user.Guid)
                    .GetDetailsAsync(cancellationToken);

                curatorFullNameFilter = person.FullName;
            }

            var orderBy = string.IsNullOrWhiteSpace(orderByDirty) ? defaultOrdering : SortingParser.Parse(orderByDirty);

            var eduPeriod = new EduPeriod(eduYear, eduTerm);
            var query = new GetCatalogQuery(eduPeriod, RequestParser.ParseStatus(projectInstanceStatus))
            {
                NumberOfIterations = RequestParser.ParseNumberOfIterations(numberOfIterations),
                NumberOfStudents = RequestParser.ParseNumberOfStudents(numberOfStudents),
                OnlyWithExternalCurator = RequestParser.ParseBooleanFilter(hasExternalCurator),
                OnlyWithoutCurator = RequestParser.ParseBooleanFilter(hasNoCurator),
                CuratorFullName = curatorFullNameFilter,
                ProgramIds = RequestParser.ParseProgramIds(programIds),
                SearchQuery = searchQuery,
                Pagination = new Pagination(pageNumber ?? 1, pageSize ?? 9),
                OrderBy = orderBy,
                OnlyForUserId = user.IsReader ? null : user.Guid,
            };

            var catalogGrain = grainFactory.GetGrain<ICatalogGrain>(Guid.Empty);

            var paginatedEntities = await catalogGrain.SearchAsync(query, cancellationToken);

            var instanceIds = paginatedEntities.Items.Select(x => x.Id);
            var currentIterations = await lowLevelModule.GetCurrentIterationsAsync(instanceIds, cancellationToken);

            var dto = new Paginated<CatalogItemDto>(paginatedEntities.Items.Select(x => MapEntity(user, x, currentIterations)), paginatedEntities.Total);

            return Results.Ok(dto);
        }

        private static CatalogItemDto MapEntity(IAuthenticatedUser user, CatalogItemDTO entity, IDictionary<InstanceId, CurrentIterationDTO> iterations)
        {
            IterationDTO? currentIteration = null;

            if (iterations.TryGetValue(entity.Id, out var iteration))
            {
                currentIteration = new IterationDTO(iteration.Beginning, iteration.Ending, iteration.TaskCount);
            }

            var permissions = new CatalogItemUserPermissions()
            {
                CanCreateIterations = user.IsAdmin || (entity.MainCurator?.UserId == user.Guid) || ((entity.MainCurator?.IsExternal ?? false) && (entity.MainProgramHead?.Id == user.Guid)),
                CanCreateProtection = user.IsAdmin || (entity.MainCurator?.UserId == user.Guid) || (entity.MainProgramHead?.Id == user.Guid),
            };

            return new CatalogItemDto()
            {
                Id = entity.Id,
                IsActive = entity.IsActive,
                Title = entity.Title,
                InstanceNumber = entity.InstanceNumber,
                PassportNumber = entity.PassportNumber,
                ProjectKind = entity.ProjectKind,
                CustomerOrganizationName = entity.CustomerOrganizationName,
                NumberOfIterations = entity.NumberOfIterations,
                NumberOfStudents = entity.NumberOfStudents,
                MainCurator = entity.MainCurator is not null ? new CuratorDTO(entity.MainCurator.PersonName, entity.MainCurator.AvatarUrl, entity.MainCurator.IsExternal) : null,
                Students = entity.Students.Select(x => new StudentDTO(x.PersonName, x.AvatarUrl, x.Role)),
                CurrentIteration = currentIteration,
                Permissions = permissions,
            };
        }

        /// <summary>
        /// Куратор по основной образовательной программе
        /// </summary>
        /// <param name="Fullname">ФИО</param>
        /// <param name="AvatarUrl">Ссылка на аватар</param>
        /// <param name="IsExternal">Внешний куратор от заказчика</param>
        public record CuratorDTO(string Fullname, string? AvatarUrl, bool IsExternal);

        /// <summary>
        /// Студент - участник проекта
        /// </summary>
        /// <param name="Fullname">ФИО</param>
        /// <param name="AvatarUrl">Ссылка на аватар</param>
        /// <param name="Role">Роль в проекте</param>
        public record StudentDTO(string Fullname, string? AvatarUrl, string? Role);

        /// <summary>
        /// Итерация проекта
        /// </summary>
        /// <param name="Beginning">Дата начала</param>
        /// <param name="Ending">Дата завершения</param>
        /// <param name="NumberOfTasks">Количество задач в итерации</param>
        public record IterationDTO(DateOnly Beginning, DateOnly Ending, int NumberOfTasks);

        public record CatalogItemDto
        {
            public required InstanceId Id { get; init; }

            public required bool IsActive { get; init; }

            public required ProjectKind ProjectKind { get; init; }

            public required InstanceNumber InstanceNumber { get; init; }

            public required ProjectPassportNumber PassportNumber { get; init; }

            public required string Title { get; init; }

            public required string? CustomerOrganizationName { get; init; }

            public required int NumberOfIterations { get; init; }

            public required int NumberOfStudents { get; init; }

            public required CuratorDTO? MainCurator { get; init; }

            public required IEnumerable<StudentDTO> Students { get; init; }

            public required IterationDTO? CurrentIteration { get; init; }

            public required CatalogItemUserPermissions Permissions { get; init; }
        }

        public record CatalogItemUserPermissions
        {
            public required bool CanCreateIterations { get; init; }

            public required bool CanCreateProtection { get; init; }
        }
    }
}
