namespace TeamProject.App.DTO.Outgoing.GradingDetails
{
    public class GradingDetailsIterationScoresDTO
    {
        /// <param name="curatorToStudent">Оценки от куратора студентам</param>
        /// <param name="studentToStudent">Оценки от студентов студентам</param>
        /// <param name="studentToCurator">Оценки от студентов куратору</param>
        public GradingDetailsIterationScoresDTO(IEnumerable<short?> curatorToStudent, IEnumerable<IEnumerable<short?>> studentToStudent, IEnumerable<short?>? studentToCurator)
        {
            CuratorToStudent = curatorToStudent;
            StudentToStudent = studentToStudent;
            StudentToCurator = studentToCurator;
        }

        public IEnumerable<short?> CuratorToStudent { get; set; }

        public IEnumerable<IEnumerable<short?>> StudentToStudent { get; set; }

        public IEnumerable<short?>? StudentToCurator { get; set; }
    }
}
