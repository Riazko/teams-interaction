namespace TeamProject.App.DTO.Outgoing.IterationGrades
{
    /// <summary>
    /// Статистика взаимного оценивания
    /// </summary>
    public class IterationGradesStatDTO
    {
        /// <summary>
        /// Количество оценок от меня другим участникам
        /// </summary>
        public int NumberOfGradesFromMeToOthers { get; init; }

        /// <summary>
        /// Количество оценок от других участников мне
        /// </summary>
        public int NumberOfGradesFromOthersToMe { get; init; }
    }
}
