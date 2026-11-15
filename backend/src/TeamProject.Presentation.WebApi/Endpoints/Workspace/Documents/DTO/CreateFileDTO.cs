using TeamProject.Shared.DTO.Incoming;

namespace TeamProject.Presentation.WebApi.Endpoints.Workspace.Documents.DTO
{
    internal class CreateFileDTO
    {
        public string? Title { get; set; } = null!;
        public string? Description { get; set; }
        public Base64SerializedFileDTO? File { get; set; }
    }
}
