namespace TeamProject.App.Customization
{
    public record ValidationFailedResponseData(IDictionary<string, string[]> Errors);
}
