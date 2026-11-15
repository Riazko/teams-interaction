namespace TeamProject.Domain.ValueObjects.Project
{
    public static class ProjectCategoriesExtensions
    {
        private const string TITLE_DIGITAL = "Цифровой";
        private const string TITLE_SOCIAL = "Социальный";
        private const string TITLE_UMNOTS = "УМНОЦ";
        private const string TITLE_DEVELOPMENT = "ESG";

        public static string? GetTitle(this ProjectCategories projectCategories)
        {
            if (projectCategories == ProjectCategories.Digital)
            {
                return TITLE_DIGITAL;
            }

            if (projectCategories == ProjectCategories.Social)
            {
                return TITLE_SOCIAL;
            }

            if (projectCategories == ProjectCategories.Umnots)
            {
                return TITLE_UMNOTS;
            }

            if (projectCategories == ProjectCategories.Development)
            {
                return TITLE_DEVELOPMENT;
            }

            return null;
        }

        public static IEnumerable<string> GetTitles(this ProjectCategories projectCategories)
        {
            List<string> titles = [];

            if (projectCategories.HasFlag(ProjectCategories.Digital))
            {
                titles.Add(TITLE_DIGITAL);
            }

            if (projectCategories.HasFlag(ProjectCategories.Social))
            {
                titles.Add(TITLE_SOCIAL);
            }

            if (projectCategories.HasFlag(ProjectCategories.Umnots))
            {
                titles.Add(TITLE_UMNOTS);
            }

            if (projectCategories.HasFlag(ProjectCategories.Development))
            {
                titles.Add(TITLE_DEVELOPMENT);
            }

            return titles;
        }
    }
}
