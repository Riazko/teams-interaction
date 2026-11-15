using TeamProject.Domain.ValueObjects.Document;

namespace TeamProject.App.DTO.Outgoing.Document
{
    /// <summary>
    /// Документ для страницы "документы". Может быть как собственно документом, так и приложением к задаче, ссылкой на внешний ресурс или виртуальной папкой.
    /// </summary>
    public class ChildDocumentDTO
    {
        /// <summary>
        /// Идентификатор файла
        /// </summary>
        public DocumentId Id { get; set; } = null!;

        /// <summary>
        /// Дата и время создания
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Название (не путать с именем файла)
        /// </summary>
        public string Title { get; set; } = null!;

        /// <summary>
        /// Описание
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Ссылка (если тип документа - ссылка на внешний ресурс)
        /// </summary>
        public string? Link { get; set; }

        /// <summary>
        /// Имя файла (если тип документа -  файл)
        /// </summary>
        public string? Filename { get; set; } = null!;

        /// <summary>
        /// Автор документа (Ф.И.О.)
        /// </summary>
        public string Author { get; set; } = null!;

        public bool CanChange { get; set; }

        public bool CanDelete { get; set; }
    }
}
