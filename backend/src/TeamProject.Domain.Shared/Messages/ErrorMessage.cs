namespace TeamProject.Domain.Shared.Messages
{
    public class ErrorMessage
    {
        public const string PROJECT_INSTANCE_COMPLETED = "Проект завершен";
        public const string GRADING_MANUALLY_CLOSED = "Период для оценивания участников проекта досрочно завершен";
        public const string FAILED_TO_SAVE_FILE = "Не удалось сохранить файл";
        public const string STORAGE_PATH_NOT_SET = "Не задан путь к хранилищу файлов";

        public const string REQUIRED = "Обязательное поле";

        public const string INVALID_REQUEST_DATA = "Некорректный запрос";
    }
}
