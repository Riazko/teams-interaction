using TeamProject.Domain.ValueObjects.Document;

namespace TeamProject.App.DTO.Outgoing.Document
{
    public class ChildDirectoryDTO
    {
        public ChildDirectoryDTO(DocumentId id, string title)
        {
            Id = id;
            Title = title;
        }


        /// <summary>
        /// Идентификатор каталога
        /// </summary>
        public DocumentId Id { get; set; } = null!;

        /// <summary>
        /// Название каталога
        /// </summary>
        public string Title { get; set; } = null!;

        /// <summary>
        /// Дата и время создания
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Автор документа (Ф.И.О.)
        /// </summary>
        public string Author { get; set; } = null!;

        public bool CanChange { get; set; }

        public bool CanDelete { get; set; }
    }
}
