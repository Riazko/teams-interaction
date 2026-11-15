using TeamProject.Domain.ValueObjects.Shared;

namespace TeamProject.Domain.ValueObjects.Period
{
    /// <summary>
    /// Учебный период (учебный год + семестр)
    /// </summary>
    public sealed class EduPeriod(EduYear year, EduTerm term) : IEquatable<EduPeriod>
    {
        public EduYear Year { get; } = year;

        public EduTerm Term { get; } = term;

        public override string ToString()
        {
            return string.Format("{0} семестр {1} уч.год", Term.ToString(), Year.ToString());
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Year.GetHashCode(), Term.GetHashCode());
        }

        public override bool Equals(object? obj)
        {
            return Equals(obj as EduPeriod);
        }

        public bool Equals(EduPeriod? other)
        {
            if (other is null)
            {
                return false;
            }

            return Year.Equals(other.Year) && Term.Equals(other.Term);
        }

        public static bool operator ==(EduPeriod? left, EduPeriod? right) => left is null ? right is null : left.Equals(right);

        public static bool operator !=(EduPeriod? left, EduPeriod? right) => !(left is null ? right is null : left.Equals(right));

        /// <summary>
        /// Проверка на устаревшую версию весов оценок от куратора/от студентов
        /// </summary>
        /// <returns>true - первая (устаревшая) версия, false - актуальная версия</returns>
        private bool IsFirstVersionOfScoreWeights()
        {
            var year = Year.GetValue();

            return year < 2019 || year == 2019 && Term == EduTerm.Autumn;
        }

        /// <summary>
        /// Получить вес оценки от куратора
        /// </summary>
        public double GetScoreWeightForCurator()
        {
            return IsFirstVersionOfScoreWeights() ? scoreWeightV1.FromCurator : scoreWeightV2.FromCurator;
        }

        /// <summary>
        /// Получить вес взаимной оценки от студентов
        /// </summary>
        public double GetScoreWeightForStudent()
        {
            return IsFirstVersionOfScoreWeights() ? scoreWeightV1.FromStudents : scoreWeightV2.FromStudents;
        }

        /// <summary>
        /// Проверка на необходимость применения устаревшего алгоритма расчета оценок
        /// </summary>
        public bool IsLegacyCalculation()
        {
            return Year.GetValue() < 2023;
        }

        private static readonly ScoreWeight scoreWeightV1 = new()
        {
            FromCurator = 0.6,
            FromStudents = 0.4,
        };

        private static readonly ScoreWeight scoreWeightV2 = new()
        {
            FromCurator = 0.7,
            FromStudents = 0.3,
        };

        public ScoreWeight GetScoreWeight()
        {
            return IsFirstVersionOfScoreWeights() ? scoreWeightV1 : scoreWeightV2;
        }

        /// <summary>
        /// Получить дату начала периода оценивания проекта
        /// </summary>
        public DateOnly GetStartDateOfPeriodForLeavingFeedback()
        {
            if (Term == EduTerm.Autumn)
            {
                return new DateOnly(Year.GetValue() + 1, Month.January.GetValue(), 15);
            }

            if (Term == EduTerm.Spring)
            {
                return new DateOnly(Year.GetValue(), Month.June.GetValue(), 15);
            }

            throw new InvalidOperationException("Unknown semester");
        }
    }
}
