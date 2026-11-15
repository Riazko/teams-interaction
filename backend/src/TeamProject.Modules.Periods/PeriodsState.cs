namespace TeamProject.Modules.Periods
{
    [GenerateSerializer]
    internal class PeriodsState
    {
        [Id(0)]
        public HashSet<EduPeriodItem> Available { get; set; } = [];

        [Id(1)]
        public EduPeriodItem? Current { get; set; }

        [GenerateSerializer]
        [Immutable]
        public record EduPeriodItem(
            [property: Id(0)] int EduYear,
            [property: Id(1)] int EduTerm);
    }
}
