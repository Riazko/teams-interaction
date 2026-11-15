using TeamProject.Domain.ValueObjects.Period;

namespace TeamProject.Modules.Periods.Storage.Data.Entities
{
    internal class PeriodEntity
    {
        private PeriodEntity()
        {
            // EF
        }

        public PeriodEntity(EduYear eduYear, EduTerm eduTerm)
        {
            EduYear = eduYear;
            EduTerm = eduTerm;
            IsCurrent = false;
        }

        public PeriodEntity(EduPeriod eduPeriod)
        {
            EduYear = eduPeriod.Year;
            EduTerm = eduPeriod.Term;
            IsCurrent = false;
        }

        public EduYear EduYear { get; private set; } = null!;

        public EduTerm EduTerm { get; private set; } = null!;

        public bool IsCurrent { get; private set; }
    }
}
