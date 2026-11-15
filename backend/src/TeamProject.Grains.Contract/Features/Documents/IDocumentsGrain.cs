using TeamProject.Grains.Contract.Features.Documents.Models;

namespace TeamProject.Grains.Contract.Features.Documents
{
    /// <summary>
    /// Документы экземпляра проекта
    /// </summary>
    public interface IDocumentsGrain : IGrainWithGuidKey
    {
        Task<DirectoryDocument> GetDirectoryAsync(Guid id, CancellationToken cancellationToken = default);

        Task UploadAsync(CancellationToken cancellationToken = default);
    }
}
