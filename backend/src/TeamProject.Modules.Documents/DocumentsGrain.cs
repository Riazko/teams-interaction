using TeamProject.Domain.ValueObjects.Document;
using TeamProject.Modules.Documents.Contract;
using TeamProject.Modules.Documents.Contract.Models;

namespace TeamProject.Modules.Documents
{
    public class DocumentsGrain : Grain, IDocumentsGrain
    {
        public Task<FolderDocument> GetRootFolderAsync(CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task ChangeFileAsync(DocumentId documentId, string title, string? description, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task ChangeLinkAsync(DocumentId documentId, Uri uri, string title, string? description, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
