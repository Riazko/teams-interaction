using TeamProject.Core.Domain.DbContexts;
using TeamProject.Core.Domain.Entities;
using TeamProject.Core.Domain.Results;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Shared;
using TeamProject.Shared.DTO.Incoming;
using TeamProject.Shared.DTO.Outgoing;

namespace TeamProject.Presentation.WebApi.Endpoints.Workspace.Actions
{
    internal class CompleteProjectEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPost("/api/v2/workspaces/{id}/close-exam-sheet", HandleAsync)
                .RequireAuthorization()
                .WithTags("workspaces")
                .WithSummary("Завершить проект")
                .Produces(StatusCodes.Status204NoContent);
        }

        private record CompleteProjectRequest(bool? HasNoDefence, short? Score, string? DifficultyLevel, Base64SerializedFileDTO? Protocol);

        private static async Task<IResult> HandleAsync(
            [FromRoute] InstanceId id,
            [FromBody] CompleteProjectRequest dto,
            ICoreDbContext dbContext,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            UploadedFile? protocol = null;

            if (dto.Protocol is not null)
            {
                if (string.IsNullOrEmpty(dto.Protocol.Name) || string.IsNullOrEmpty(dto.Protocol.Base64))
                {
                    return Results.BadRequest(new FailureDTO("Отсутствует файл с протоколом"));
                }

                var uploadedExt = Path.GetExtension(dto.Protocol.Name);

                if (!ProjectInstanceProtocolEntity.ALLOWED_FILE_EXTENSIONS.Contains(uploadedExt.TrimStart('.'), StringComparer.OrdinalIgnoreCase))
                {
                    return Results.BadRequest(new FailureDTO($"Формат файла {uploadedExt} не разрешен"));
                }

                if (!UploadedFile.TryCreateFromBase64String(dto.Protocol.Name, dto.Protocol.Base64, out protocol))
                {
                    return Results.BadRequest(new FailureDTO("Не удалось десериализовать тело файла"));
                }

                if (ProjectInstanceProtocolEntity.MAX_FILE_SIZE_IN_BYTES < protocol.Content.Length)
                {
                    return Results.BadRequest(new FailureDTO($"Превышен допустимый размер файла {ProjectInstanceProtocolEntity.MAX_FILE_SIZE_IN_MEGABYTES} Мб"));
                }
            }

            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(id, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            Result result;

            if (dto.HasNoDefence ?? false)
            {
                result = projectInstance.CompleteWithoutDefence(user, protocol);
            }
            else
            {
                if (!ProjectLevel.TryParse(dto.DifficultyLevel, out var level))
                {
                    return Results.BadRequest(new FailureDTO("Некорректное значение уровня сложности проекта"));
                }

                if (dto.Score is null)
                {
                    return Results.BadRequest(new FailureDTO("Не указана СОЭК"));
                }

                result = projectInstance.Complete(user, level, dto.Score.Value, protocol);
            }

            if (result)
            {
                await dbContext.SaveChangesAsync(cancellationToken);

                return Results.NoContent();
            }
            else
            {
                return Results.UnprocessableEntity(new FailureDTO(result.Errors));
            }
        }
    }
}
