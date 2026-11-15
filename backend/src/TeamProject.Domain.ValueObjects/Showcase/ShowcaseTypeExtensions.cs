namespace TeamProject.Domain.ValueObjects.Showcase
{
    public static class ShowcaseTypeExtensions
    {
        public static IEnumerable<string> GetTitles(this ShowcaseType showcaseType)
        {
            var result = new List<string>();

            if (showcaseType.HasFlag(ShowcaseType.DigitalChairShowcase))
            {
                result.Add("Лучшие проекты ЦК");
            }

            if (showcaseType.HasFlag(ShowcaseType.EducationalProgramShowcase))
            {
                result.Add("Лучшие проекты ОП");
            }

            if (showcaseType.HasFlag(ShowcaseType.ExamplesShowcase))
            {
                result.Add("Примеры лучших проектов");
            }

            if (showcaseType.HasFlag(ShowcaseType.ForStudentsShowcase))
            {
                result.Add("Витрина проектов для студентов");
            }

            if (showcaseType.HasFlag(ShowcaseType.UnivercityShowcase))
            {
                result.Add("Лучшие проекты УрФУ");
            }

            return result;
        }
    }
}
