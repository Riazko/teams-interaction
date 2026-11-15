using TeamProject.Domain.ValueObjects.Document;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Modules.Documents.Contract.Models;

namespace TeamProject.Modules.Documents.Contract
{
    public interface IDocumentsGrain : IGrainWithGuidKey
    {
        Task<FolderDocument> GetRootFolderAsync(CancellationToken cancellationToken = default);

        //Task<DocumentId> CreateFile(UploadedFile uploadedFile, string title, string? description, CancellationToken cancellationToken = default);

        //Task<DocumentId> CreateLink(Uri uri, string title, string? description, CancellationToken cancellationToken = default);

        Task ChangeFileAsync(DocumentId documentId, string title, string? description, CancellationToken cancellationToken = default);

        Task ChangeLinkAsync(DocumentId documentId, Uri uri, string title, string? description, CancellationToken cancellationToken = default);

        //Task RemoveFileAsync(DocumentId documentId, CancellationToken cancellationToken = default);

        //Task RemoveLinkAsync(DocumentId documentId, CancellationToken cancellationToken = default);
    }
}
