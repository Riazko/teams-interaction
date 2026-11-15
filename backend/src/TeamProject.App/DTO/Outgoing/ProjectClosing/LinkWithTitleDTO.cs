namespace TeamProject.App.DTO.Outgoing.ProjectClosing
{
    public class LinkWithTitleDTO(Guid id, bool isEditable, string url, string? title)
    {
        public Guid Id => id;

        public string Url => url;

        public string? Title => title;

        public bool IsEditable => isEditable;
    }
}
