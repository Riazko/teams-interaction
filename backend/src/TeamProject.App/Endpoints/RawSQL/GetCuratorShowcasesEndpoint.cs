using Microsoft.AspNetCore.Mvc;
using Npgsql;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Showcase;
using TeamProject.Infrastructure.Auth;

namespace TeamProject.App.Endpoints.RawSQL
{
    public class GetCuratorShowcasesEndpoint : Shared.IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/export/curators-showcases", HandleAsync)
                .RequireAuthorization(AuthorizationPolicyName.Integrations)
                .WithSummary("API предоставления данных об опубликованных витринах у кураторов")
                .WithTags("export")
                .Produces(StatusCodes.Status200OK, typeof(IEnumerable<GetCuratorShowcasesResponse>));
        }

        private static async Task<IResult> HandleAsync(
            [FromQuery] int year,
            [FromQuery] int? term,
            NpgsqlConnection dbConnection,
            ISystemUser user,
            CancellationToken cancellationToken)
        {
            if (!user.Name.Equals("ssnpr"))
            {
                return Results.Forbid();
            }

            var sqlQuery =
                "select project_instance.id, lower(u.username), project.title, project_instance.experts_score, project_instance.site_published_at, project_instance.selected_showcases, " +
                    "exists(select * from project_instance_external_feedback where instance_id = project_instance.id) " +
                    "or " +
                    "exists(select * from project_instance_protection_feedback where instance_id = project_instance.id and role_id in (@role_customer, @role_expert) and is_partner) " +
                    "or " +
                    "exists(select * from project_instance_result_expert where instance_id = project_instance.id) as has_ext_feedback " +
                "from project " +
                "join project_program on project.id = project_program.project_id " +
                "join project_instance on project_instance.project_id = project.id " +
                "join pe_project as subgroup on subgroup.id_project_lkp = project.id and subgroup.id_program_lkp = project_program.id and subgroup.instance_id = project_instance.id " +
                "left join project_instance_permission_to_publish on project_instance_permission_to_publish.instance_id = project_instance.id " +
                "left join \"user\" u on subgroup.curator_guid = u.person_id " +
                "where " +
                    "project_instance.completed and " +
                    "project.edu_year = @eduYear and " +
                    (term.HasValue ? "project.edu_term = @eduTerm and " : string.Empty) +
                    "project_program.is_main and " +
                    "u.id is not null and " +
                    "(project_instance.auto_published or project_instance_permission_to_publish.publish) and " +
                    "project_instance.selected_showcases <> 0 and " +
                    "project_instance.selected_showcases <> @forStudentShowcase";

            await dbConnection.OpenAsync(cancellationToken);

            var dbCommand = dbConnection.CreateCommand();

            dbCommand.CommandText = sqlQuery;
            dbCommand.Parameters.AddWithValue("@forStudentShowcase", (int)ShowcaseType.ForStudentsShowcase);
            dbCommand.Parameters.AddWithValue("@eduYear", year);
            dbCommand.Parameters.AddWithValue("@role_customer", (int)UserRoleInProject.Customer);
            dbCommand.Parameters.AddWithValue("@role_expert", (int)UserRoleInProject.Expert);

            if (term.HasValue)
            {
                dbCommand.Parameters.AddWithValue("@eduTerm", term.Value);
            }

            using var reader = await dbCommand.ExecuteReaderAsync(cancellationToken);

            var response = new List<GetCuratorShowcasesResponse>();

            while (await reader.ReadAsync(cancellationToken))
            {
                var responseRow = new GetCuratorShowcasesResponse()
                {
                    ProjectInstanceId = reader.GetGuid(0),
                    CuratorId = reader.GetString(1),
                    ProjectTitle = reader.GetString(2),
                    ExpertScore = reader.IsDBNull(3) ? null : reader.GetInt16(3),
                    PublishedAt = reader.IsDBNull(4) ? null : DateOnly.FromDateTime(reader.GetDateTime(4)),
                    Showcases = ((ShowcaseType)(reader.IsDBNull(5) ? 0 : reader.GetInt32(5))).GetTitles(),
                    HasPartnerFeedback = reader.GetBoolean(6),
                };

                response.Add(responseRow);
            }

            await reader.CloseAsync();
            await dbConnection.CloseAsync();

            return Results.Ok(response);
        }

        private record GetCuratorShowcasesResponse
        {
            /// <summary>
            /// ID экземпляра проекта
            /// </summary>
            public Guid ProjectInstanceId { get; init; }

            /// <summary>
            /// куратор проекта (SAMAccount)
            /// </summary>
            public string CuratorId { get; init; } = null!;

            /// <summary>
            /// Название проекта
            /// </summary>
            public string ProjectTitle { get; init; } = null!;

            /// <summary>
            /// СОЭК экземпляра проекта
            /// </summary>
            public short? ExpertScore { get; init; }

            /// <summary>
            /// Дата публикации сайта-визитки
            /// </summary>
            public DateOnly? PublishedAt { get; init; }

            /// <summary>
            /// список опубликованных витрин (код и человекопонятное название (если есть на бэке)
            /// </summary>
            public IEnumerable<string> Showcases { get; init; } = null!;

            public bool HasPartnerFeedback { get; init; }
        }
    }
}
