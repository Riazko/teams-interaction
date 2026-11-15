using TeamProject.Core.Domain.DbContexts;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Shared;
using TeamProject.Shared.DTO.Incoming;
using TeamProject.Shared.DTO.Outgoing;

namespace TeamProject.Presentation.WebApi.Endpoints.Workspace.Site
{
    internal class UploadMainImageForSiteEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPut("/api/v2/workspaces/{id}/project-result/preview", HandleAsync)
                .RequireAuthorization()
                .WithTags("workspaces")
                .WithSummary("Загрузить главное изображение для сайта-визитки")
                .Produces(StatusCodes.Status204NoContent);
        }

        private record UploadMainImageForSiteRequest(Base64SerializedFileDTO? File);

        private const int MAX_FILE_SIZE_IN_MEGABYTES = 10;
        private const int MAX_FILE_SIZE_IN_BYTES = MAX_FILE_SIZE_IN_MEGABYTES * 1024 * 1024;
        private readonly static string[] ALLOWED_FILE_EXT = ["jpeg", "jpg", "png"];

        private static async Task<IResult> HandleAsync(
            [FromRoute] InstanceId id,
            [FromBody] UploadMainImageForSiteRequest requestDTO,
            ICoreDbContext dbContext,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            if (requestDTO.File is null || requestDTO.File.Name is null || requestDTO.File.Base64 is null)
            {
                return Results.BadRequest(new FailureDTO("Отсутствуют сведения о загружаемом файле"));
            }

            var uploadedExt = Path.GetExtension(requestDTO.File.Name);

            if (!ALLOWED_FILE_EXT.Contains(uploadedExt.TrimStart('.'), StringComparer.OrdinalIgnoreCase))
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

            var result = projectInstance.UploadMainImageForSite(user, uploadedFile);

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
