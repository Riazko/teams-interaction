using TeamProject.Core.Domain.DbContexts;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Presentation.WebApi.Endpoints.Workspace.Documents.Validators;
using TeamProject.Shared;
using TeamProject.Shared.DTO.Incoming;
using TeamProject.Shared.DTO.Outgoing;

namespace TeamProject.Presentation.WebApi.Endpoints.Workspace.Documents
{
    internal class CreateProjectReportEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPut("/api/v2/workspaces/{id}/documents/results/report", HandleAsync)
                .RequireAuthorization()
                .WithTags("workspaces")
                .WithSummary("Загрузить отчет по проекту")
                .Produces(StatusCodes.Status204NoContent);
        }

        private const int MAX_FILE_SIZE_IN_MEGABYTES = 30;
        private const int MAX_FILE_SIZE_IN_BYTES = MAX_FILE_SIZE_IN_MEGABYTES * 1024 * 1024;

        private class CreateProjectReportRequest
        {
            public string? Title { get; set; }
            public Base64SerializedFileDTO? File { get; set; }
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] InstanceId id,
            [FromBody] CreateProjectReportRequest requestDTO,
            ICoreDbContext dbContext,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            if (requestDTO.File is null || requestDTO.File.Name is null || requestDTO.File.Base64 is null)
            {
                return Results.BadRequest(new FailureDTO("Отсутствует файл с отчетом"));
            }

            var uploadedExt = Path.GetExtension(requestDTO.File.Name);

            if (FileValidator.VIDEO_FILE_EXTENSIONS.Contains(uploadedExt.TrimStart('.'), StringComparer.OrdinalIgnoreCase))
            {
                return Results.BadRequest(new FailureDTO($"Формат файла {uploadedExt} не разрешен"));
            }

            if (!UploadedFile.TryCreateFromBase64String(requestDTO.File.Name, requestDTO.File.Base64, out var uploadedFile))
            {
                return Results.BadRequest(new FailureDTO("Не удалось десериализовать тело файла"));
            }

            if (MAX_FILE_SIZE_IN_BYTES < uploadedFile.Content.Length)
            {
                return Results.BadRequest(new FailureDTO($"Превышен допустимый размер файла ({MAX_FILE_SIZE_IN_MEGABYTES} Мб)"));
            }

            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(id, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            var result = projectInstance.CreateProjectReport(user, uploadedFile, requestDTO.Title ?? "Отчет по проекту");

            if (result.IsFailure)
            {
                return Results.UnprocessableEntity(new FailureDTO(result.Errors));
            }

            await dbContext.SaveChangesAsync(cancellationToken);

            return Results.NoContent();
        }
    }
}
