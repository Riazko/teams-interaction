namespace TeamProject.Presentation.WebApi.Endpoints.Workspace.Documents.Validators
{
    internal static class LinkValidator
    {
        public static bool IsValid(string link)
        {
            try
            {
                _ = new Uri(link);
            }
            catch
            {
                return false;
            }
            return true;
        }
    }
}
