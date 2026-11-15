namespace TeamProject.App.DTO.Outgoing.GradingResult
{
    public class GradingResultStatusDTO
    {
        /// <summary>
        /// Признак закрытия периода оценивания
        /// </summary>
        public bool IsScoringClosed { get; init; }

        /// <summary>
        /// Признак завершенности проекта
        /// </summary>
        public bool IsProjectCompleted { get; init; }

        /// <summary>
        /// Пользователю разрешено досрочно закрыть период оценивания последней итерации
        /// </summary>
        public bool CanCloseScoring { get; init; }

        /// <summary>
        /// Пользователю разрешено закрыть ведомость проекта
        /// </summary>
        public bool CanCompleteProject { get; init; }

        /// <summary>
        /// Пользователю разрешено открыть ведомость проекта
        /// </summary>
        public bool CanUncompleteProject { get; init; }

        /// <summary>
        /// Пользователю разрешено выставить СОЭК
        /// </summary>
        public bool CanSetExpertsScore { get; init; }

        /// <summary>
        /// Включение режима совместимости со старыми проектами (несколько СОЭК и группировка студентов - по подгруппам)
        /// </summary>
        public bool HasLegacyExpertsScores { get; init; }

        /// <summary>
        /// Пользователю разрешено скачивание протокола экспертной комиссии
        /// </summary>
        public bool CanDownloadProtocol { get; init; }
    }
}
