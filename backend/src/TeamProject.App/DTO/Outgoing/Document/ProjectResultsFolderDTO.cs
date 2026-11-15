using TeamProject.Domain.ValueObjects.Document;

namespace TeamProject.App.DTO.Outgoing.Document
{
    /// <summary>
    /// Содержимое папки "Результаты проекта"
    /// </summary>
    public class ProjectResultsFolderDTO
    {
        public ProjectResultsFolderDTO(FolderContentDTO content)
        {
            Content = content;
        }

        public DocumentId? ReportId { get; private set; }

        public DocumentId? PresentationId { get; private set; }

        public FolderContentDTO Content { get; }

        public bool CanCreate { get; set; }

        public bool CanPublish { get; set; }

        public PublishedDTO? Published { get; set; }

        /// <summary>
        /// Указать идентификатор документа, содержащего отчет по проекту
        /// </summary>
        public void SetReportId(DocumentId documentId)
        {
            ReportId = documentId;
        }

        /// <summary>
        /// Указать идентификатор документа, содержащего презентацию проекта
        /// </summary>
        public void SetPresentationId(DocumentId documentId)
        {
            PresentationId = documentId;
        }
    }
}
