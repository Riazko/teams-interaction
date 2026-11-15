namespace TeamProject.App.DTO.Outgoing.ProjectClosing
{
    public record ProjectInstanceResultIndustryExpertDTO
    {
        public Guid Id { get; init; }

        public string PersonName { get; init; } = null!;

        public string OrganizationName { get; init; } = null!;

        public string JobPosition { get; init; } = null!;

        public string? Feedback { get; init; }
    }
}
