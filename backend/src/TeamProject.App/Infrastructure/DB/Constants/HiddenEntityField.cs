namespace TeamProject.App.Infrastructure.DB.Constants
{
    /// <summary>
    /// Скрытые поля сущностей
    /// </summary>
    public class HiddenEntityField
    {
        /// <summary>
        /// Признак удаленной записи
        /// </summary>
        public const string IS_DELETED = "isDeleted";

        /// <summary>
        /// Дата и время создания записи
        /// </summary>
        public const string CREATED_AT = "createdAt";

        /// <summary>
        /// Дата и время обновления записи
        /// </summary>
        public const string UPDATED_AT = "updatedAt";

        /// <summary>
        /// Дата и время удаления записи
        /// </summary>
        public const string DELETED_AT = "deletedAt";
    }
}
