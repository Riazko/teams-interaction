namespace TeamProject.App.DTO.Outgoing.ProjectClosing
{
    /// <summary>
    /// Данные итогов проекта для конкретного экземпляра
    /// </summary>
    public class ProjectInstanceResultDTO
    {
        public string Status { get; set; } = null!;

        /// <summary>
        /// Название проекта для итогов
        /// </summary>
        public string? ProjectTitle { get; set; }

        /// <summary>
        /// Цель проекта
        /// </summary>
        public string? ProjectGoal { get; set; }

        /// <summary>
        /// Результат проекта
        /// </summary>
        public string? ProjectResult { get; set; }

        /// <summary>
        /// Данные по заказчику
        /// </summary>
        public ProjectInstanceResultCustomerDTO? Customer { get; set; } = null!;

        /// <summary>
        /// Данные по экспертам
        /// </summary>
        public IEnumerable<ProjectInstanceResultExpertDTO> Experts { get; set; } = null!;

        /// <summary>
        /// Категории проекта
        /// </summary>
        public ProjectCategoriesDTO ProjectCategories { get; set; } = null!;

        public record ProjectCategoriesDTO
        {
            public bool IsDigital { get; set; }
            public bool IsSocial { get; set; }
            public bool IsUmnots { get; set; }
            public bool IsDevelopment { get; set; }
        }

        /// <summary>
        /// Данные по куратору
        /// </summary>
        public ProjectInstanceResultCuratorDTO? Curator { get; set; } = null!;

        /// <summary>
        /// Отраслевые эксперты
        /// </summary>
        public IEnumerable<ProjectInstanceResultIndustryExpertDTO> IndustryExperts { get; set; } = null!;

        /// <summary>
        /// Отчет по проекту
        /// </summary>
        public FileWithTitleDTO? Report { get; set; }

        /// <summary>
        /// Презентация
        /// </summary>
        public FileWithTitleDTO? Presentation { get; set; }

        /// <summary>
        /// Есть ли протокол
        /// </summary>
        public bool HasProtocol { get; set; }

        /// <summary>
        /// Признак опубликованности файлов результатов проекта
        /// </summary>
        public bool IsResultFilesPublished { get; set; }

        /// <summary>
        /// Признак закрытия ведомости по проекту
        /// </summary>
        public bool IsExamSheetClosed { get; set; }

        /// <summary>
        /// Признак завершения всех итераций проекта
        /// </summary>
        public bool IsIterationsCompleted { get; set; }

        /// <summary>
        /// Уровень сложности по итогам проекта
        /// </summary>
        public string? DifficultyLevel { get; set; }

        /// <summary>
        /// СОЭК
        /// </summary>
        public short? ExpertsScore { get; set; }

        /// <summary>
        /// Вычисленная средняя оценка от заказчика и экспертов
        /// </summary>
        public int? AverageExternalScore { get; set; }

        /// <summary>
        /// Превью для витрины проекта
        /// </summary>
        public FileWithTitleDTO? Preview { get; set; }

        /// <summary>
        /// Изображения к результату проекта
        /// </summary>
        public IEnumerable<FileWithTitleDTO> Images { get; set; } = null!;

        /// <summary>
        /// Дополнительные материалы по проекту
        /// </summary>
        public IEnumerable<FileWithTitleDTO> Attachments { get; set; } = null!;

        /// <summary>
        /// Ссылки
        /// </summary>
        public IEnumerable<LinkWithTitleDTO> Links { get; set; } = null!;

        /// <summary>
        /// Отзыв команды
        /// </summary>
        public string? TeamFeedback { get; set; }

        /// <summary>
        /// Отзыв РОПа
        /// </summary>
        public string? ProgramHeadFeedback { get; set; }

        /// <summary>
        /// Отзыв админа
        /// </summary>
        public string? AdminFeedback { get; set; }

        /// <summary>
        /// "Кандидат на витрину лучших проектов ОП" - от студентов
        /// </summary>
        public bool? RecommendedByStudents { get; set; }

        /// <summary>
        /// "Кандидат на витрину лучших проектов ОП" - от куратора
        /// </summary>
        public bool? RecommendedByCurator { get; set; }

        /// <summary>
        /// "Кандидат на витрину лучших проектов ОП" - от РОПа
        /// </summary>
        public bool? RecommendedByProgramHead { get; set; }

        /// <summary>
        /// "Кандидат на витрину лучших проектов ОП" - от админа (ЗП)
        /// </summary>
        public bool? RecommendedByAdmin { get; set; }

        /// <summary>
        /// "Кандидат на витрину лучших проектов ОП"
        /// </summary>
        public bool? IsCandidateForPublishing { get; set; }

        /// <summary>
        /// Одобрено куратором (ожидает проверки РОПом)
        /// </summary>
        public bool ApprovedByCurator { get; set; }

        /// <summary>
        /// Одобрено РОПом (ожидает проверки заказчиком)
        /// </summary>
        public bool ApprovedByProgramHead { get; set; }

        /// <summary>
        /// Разрешения для текущего пользователя
        /// </summary>
        public ProjectInstanceResultPermissionsDTO Permissions { get; set; } = null!;

        /// <summary>
        /// Публикация на витринах
        /// </summary>
        public ProjectInstanceResultShowcasesDTO Showcases { get; set; } = null!;
    }
}
