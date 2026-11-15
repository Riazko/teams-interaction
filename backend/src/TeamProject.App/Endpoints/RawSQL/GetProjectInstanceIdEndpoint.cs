using Microsoft.AspNetCore.Mvc;
using Npgsql;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.RawSQL
{
    public class GetProjectInstanceIdEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/instances/{projectId}/{instanceNumber}/id", HandleAsync)
                .AllowAnonymous()
                .WithTags("programs")
                .WithSummary("Получение образовательных программ пользователя-РОПа")
                .Produces(StatusCodes.Status200OK);
        }

        private record GetProjectInstanceIdResponse(Guid Id);

        private static async Task<IResult> HandleAsync(
            [FromRoute] int projectId,
            [FromRoute] int instanceNumber,
            NpgsqlConnection dbConnection,
            CancellationToken cancellationToken)
        {
            await dbConnection.OpenAsync(cancellationToken);

            using var command = dbConnection.CreateCommand();

            command.CommandText = "select id from project_instance where project_id = @projectId and \"number\" = @instanceNumber";
            command.Parameters.AddWithValue("@projectId", projectId);
            command.Parameters.AddWithValue("@instanceNumber", instanceNumber);

            var instanceId = await command.ExecuteScalarAsync(cancellationToken);

            await dbConnection.CloseAsync();

            return instanceId is null ? Results.NotFound() : Results.Ok(new GetProjectInstanceIdResponse((Guid)instanceId));
        }
    }
}
