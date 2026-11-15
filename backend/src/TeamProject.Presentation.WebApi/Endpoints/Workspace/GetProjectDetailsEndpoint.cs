using TeamProject.Core.Domain.DbContexts;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Shared;

namespace TeamProject.Presentation.WebApi.Endpoints.Workspace
{
    internal class GetProjectDetailsEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/workspaces/{instanceId}/details", HandleAsync)
                .RequireAuthorization()
                .WithTags("workspaces");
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

            var dto = await MapToDTO(projectInstance, cancellationToken);

            return Results.Ok(dto);
        }

        #region Mapping

        private static async Task<object> MapToDTO(ProjectInstance projectInstance, CancellationToken cancellationToken = default)
        {
            var project = projectInstance.Project;
            var mainThematicGroup = projectInstance.Project.ThematicGroups.Single(x => x.IsMain);

            var periodDto = new ProjectDetailsPeriodDTO(projectInstance.EduPeriod.Year.GetValue(), projectInstance.EduPeriod.Term.GetValue());

            if (project.Kind == ProjectKind.INTERPROGRAM)
            {
                var mainThematicGroupDTO = await MapThematicGroupToDtoAsync(mainThematicGroup, cancellationToken);
                var mapThematicGroupTasks = project.ThematicGroups.Where(x => !x.IsMain).Select(async x => await MapThematicGroupToDtoAsync(x, cancellationToken));
                var additionalThematicGroupDtos = await Task.WhenAll(mapThematicGroupTasks);

                var dtoIPP = new InterprogramProjectDetailsDTO()
                {
                    Period = periodDto,
                    Kind = projectInstance.Project.Kind.ToString(),
                    PassportNumber = projectInstance.Project.PassportNumber.Value,
                    Title = projectInstance.Project.Title,
                    Description = project.Description,
                    Criteria = project.Criteria,
                    Result = project.Result,
                    Goal = project.Goal,
                    Experts = project.Experts,
                    CustomerOrganizationName = project.CustomerOrganizationTitle.Value,
                    CustomerPersonName = project.CustomerPersonName,
                    Attachments = project.Attachments.Select(att => new ProjectDetailsAttachmentDTO(att.Id, att.Name)),
                    ThematicGroups = new ProjectDetailsThematicGroupsDTO(mainThematicGroupDTO, additionalThematicGroupDtos),
                };

                return dtoIPP;
            }
            else
            {
                var eduProgramDto = await MapProgramToDtoAsync(mainThematicGroup.Program, cancellationToken);

                var dtoMPP = new MonoprogramProjectDetailsDTO()
                {
                    Period = periodDto,
                    Kind = project.Kind.ToString(),
                    PassportNumber = project.PassportNumber.Value,
                    Title = project.Title,
                    Description = project.Description,
                    Criteria = project.Criteria,
                    Result = project.Result,
                    Goal = project.Goal,
                    Experts = mainThematicGroup.Experts ?? project.Experts,
                    CustomerOrganizationName = project.CustomerOrganizationTitle.Value,
                    CustomerPersonName = project.CustomerPersonName,
                    Attachments = project.Attachments.Select(att => new ProjectDetailsAttachmentDTO(att.Id, att.Name)),
                    Program = eduProgramDto,
                    Level = mainThematicGroup.Level.ToString(),
                    ShortTitle = mainThematicGroup.ShortTitle,
                    TitleForDiploma = mainThematicGroup.TitleForDiploma,
                    Category = mainThematicGroup.Category.ToString(),
                    Competences = mainThematicGroup.Competences,
                };

                return dtoMPP;
            }
        }

        private static async Task<ProjectDetailsThematicGroupDTO> MapThematicGroupToDtoAsync(ThematicGroup thematicGroup, CancellationToken cancellationToken = default)
        {
            var eduProgramDto = await MapProgramToDtoAsync(thematicGroup.Program, cancellationToken);

            return new ProjectDetailsThematicGroupDTO()
            {
                Program = eduProgramDto,
                Level = thematicGroup.Level.ToString(),
                ShortTitle = thematicGroup.ShortTitle,
                TitleForDiploma = thematicGroup.TitleForDiploma,
                Description = thematicGroup.Description,
                Criteria = thematicGroup.Criteria,
                Result = thematicGroup.Result,
                Experts = thematicGroup.Experts,
                Competences = thematicGroup.Competences,
                Category = thematicGroup.Category.ToString(),
            };
        }

        private static async Task<ProjectDetailsProgramDTO> MapProgramToDtoAsync(EduProgram program, CancellationToken cancellationToken = default)
        {
            ProjectDetailsRopDTO? ropDTO = null;

            if (program.ManagerId is not null)
            {
                var person = await program.GetProgramManagerAsync(cancellationToken);

                ropDTO = new ProjectDetailsRopDTO(person.FullName, person.EmailAddress?.Value);
            }

            return new ProjectDetailsProgramDTO(program.Code.Value, program.Title, ropDTO);
        }

        #endregion

        #region DTO

        private record ProjectDetailsPeriodDTO(int Year, int Term);
        private record ProjectDetailsAttachmentDTO(int Id, string Name);
        private record ProjectDetailsThematicGroupsDTO(ProjectDetailsThematicGroupDTO Main, IEnumerable<ProjectDetailsThematicGroupDTO> Additional);
        private record ProjectDetailsProgramDTO(string Code, string Title, ProjectDetailsRopDTO? ProgramHead);
        private record ProjectDetailsRopDTO(string Fullname, string? Email);

        private class MonoprogramProjectDetailsDTO
        {
            public ProjectDetailsPeriodDTO Period { get; set; } = null!;

            public string Kind { get; set; } = null!;

            public string PassportNumber { get; set; } = null!;

            public string Title { get; set; } = null!;

            public string? Description { get; set; }

            public string? Result { get; set; }

            public string? Criteria { get; set; }

            public string? Goal { get; set; }

            public string? Experts { get; set; }

            public string? CustomerOrganizationName { get; set; }

            public string? CustomerPersonName { get; set; }

            public IEnumerable<ProjectDetailsAttachmentDTO> Attachments { get; set; } = null!;

            // описание единственной тематической группы

            public ProjectDetailsProgramDTO Program { get; set; } = null!;

            public string Level { get; set; } = null!;

            public string? ShortTitle { get; set; }

            public string? TitleForDiploma { get; set; }

            public string? Category { get; set; }

            public string? Competences { get; set; }
        }

        private class InterprogramProjectDetailsDTO
        {
            public ProjectDetailsPeriodDTO Period { get; set; } = null!;

            public string Kind { get; set; } = null!;

            public string PassportNumber { get; set; } = null!;

            public string Title { get; set; } = null!;

            public string? Description { get; set; }

            public string? Result { get; set; }

            public string? Criteria { get; set; }

            public string? Goal { get; set; }

            public string? Experts { get; set; }

            public string? CustomerOrganizationName { get; set; }

            public string? CustomerPersonName { get; set; }

            public IEnumerable<ProjectDetailsAttachmentDTO> Attachments { get; set; } = null!;

            /// <summary>
            /// Тематические группы
            /// </summary>
            public ProjectDetailsThematicGroupsDTO ThematicGroups { get; set; } = null!;
        }

        /// <summary>
        /// Тематическая группа проекта
        /// </summary>
        private class ProjectDetailsThematicGroupDTO
        {
            /// <summary>
            /// Образовательная программа
            /// </summary>
            public ProjectDetailsProgramDTO Program { get; set; } = null!;

            /// <summary>
            /// Уровень проекта
            /// </summary>
            public string Level { get; set; } = null!;

            /// <summary>
            /// Краткое название проекта
            /// </summary>
            public string? ShortTitle { get; set; }

            /// <summary>
            /// Название проекта для диплома
            /// </summary>
            public string? TitleForDiploma { get; set; }

            /// <summary>
            /// Описание
            /// </summary>
            public string? Description { get; set; }

            /// <summary>
            /// Ожидаемые результаты
            /// </summary>
            public string? Result { get; set; }

            /// <summary>
            /// Критерии оценивания
            /// </summary>
            public string? Criteria { get; set; }

            /// <summary>
            /// Эксперты
            /// </summary>
            public string? Experts { get; set; }

            /// <summary>
            /// Тип проводимых работ (категория проекта)
            /// </summary>
            public string? Category { get; set; }

            /// <summary>
            /// Формируемые компетенции
            /// </summary>
            public string? Competences { get; set; }
        }

        #endregion
    }
}
