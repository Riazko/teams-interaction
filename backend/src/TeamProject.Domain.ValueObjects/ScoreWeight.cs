namespace TeamProject.Domain.ValueObjects
{
    /// <summary>
    /// Веса оценок в итерациях
    /// </summary>
    public record ScoreWeight
    {
        /// <summary>
        /// Вес оценки от куратора
        /// </summary>
        public double FromCurator { get; init; }

        /// <summary>
        /// Вес оценки от студентов
        /// </summary>
        public double FromStudents { get; init; }
    }
}
