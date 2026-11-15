using TeamProject.Modules.Documents.Contract.Models;

namespace TeamProject.Modules.Documents
{
    [GenerateSerializer]
    internal class DocumentsState
    {
        [Id(0)]
        internal List<FolderDocument> Folders { get; set; } = [];
    }
}
