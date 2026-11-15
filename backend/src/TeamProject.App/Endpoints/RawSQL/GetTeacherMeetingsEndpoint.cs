using Microsoft.AspNetCore.Mvc;
using Npgsql;
using System.Data;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.RawSQL
{
    internal class GetTeacherMeetingsEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/teachers/{teacherId}/meetings", HandleAsync)
                .AllowAnonymous()
                .WithSummary("Получение встреч заданного преподавателя")
                .WithTags("teachers")
                .Produces(StatusCodes.Status200OK, typeof(IEnumerable<TeacherMeetingDTO>));
        }

        public record TeacherMeetingDTO(string Id, string Title, DateOnly Date, TimeOnly BeginTime, TimeOnly EndTime)
        {
            public string? Description { get; init; }
            public string? Location { get; init; }
            public string ProjectTitle { get; init; } = null!;
            public int InstanceNumber { get; init; }
            public IEnumerable<string> Participants { get; init; } = null!;
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] string teacherId,
            NpgsqlConnection dbConnection,
            CancellationToken cancellationToken
            )
        {
            var sqlQuery =
                "select e.id, e.title, e.begin_date, to_char(e.begin_time, 'HH24:MI:SS') time1, to_char(e.end_time, 'HH24:MI:SS') time2, e.fulltext, e.\"location\", i.\"number\", p.title project_title, " +
                "(select string_agg(fullname, '|') from \"user\" where person_id = any(e.participant_ids)) as participants " +
                "from pe_event e " +
                "join \"user\" u on u.person_id = any(e.participant_ids) " +
                "join project_instance i on e.instance_id = i.id " +
                "join project p on i.project_id = p.id " +
                "where u.tkey = @teacher_key and not e.deleted;";

            await dbConnection.OpenAsync(cancellationToken);

            var dbCommand = dbConnection.CreateCommand();

            dbCommand.CommandText = sqlQuery;
            dbCommand.Parameters.AddWithValue("@teacher_key", teacherId);

            var meetings = new List<TeacherMeetingDTO>();

            using var reader = await dbCommand.ExecuteReaderAsync(cancellationToken);

            while (reader.Read())
            {
                var meeting = new TeacherMeetingDTO(
                    reader.GetGuid("id").ToString().ToLower(),
                    reader.GetString("title"),
                    DateOnly.FromDateTime(reader.GetDateTime("begin_date")),
                    TimeOnly.Parse(reader.GetString("time1")),
                    TimeOnly.Parse(reader.GetString("time2")))
                {
                    Description = reader.GetString("fulltext"),
                    Location = reader.GetString("location"),
                    InstanceNumber = reader.GetInt32("number"),
                    ProjectTitle = reader.GetString("project_title"),
                    Participants = reader.GetString("participants").Split('|').OrderBy(x => x),
                };

                meetings.Add(meeting);
            }

            await reader.CloseAsync();
            await dbConnection.CloseAsync();

            return Results.Ok(meetings);
        }
    }
}
