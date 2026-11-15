using TeamProject.App.DTO.Outgoing.Person;
using TeamProject.Domain.ValueObjects.Shared;

namespace TeamProject.App.DTO.Outgoing.IterationGrades
{
    public class IterationGradesDTO
    {
        /// <summary>
        /// Текущий пользователь является куратором?
        /// </summary>
        public bool IsCurator { get; set; }

        public DateRange GradingPeriod { get; set; } = null!;

        public bool IsGradingPeriodOpened
        {
            get => GradingPeriod.IsTodayInRange();
        }

        public PersonDTO? Curator { get; set; }

        public IterationGradesGradeDTO? GradeFromCurator { get; set; }

        public IterationGradesGradeDTO? GradeToCurator { get; set; }

        public IEnumerable<IterationGradesThematicGroupDTO> ThematicGroups { get; set; } = null!;

        public IEnumerable<string> Comments { get; set; } = null!;

        public IterationGradesStatDTO? MutualGradingInfo { get; set; }
    }
}
