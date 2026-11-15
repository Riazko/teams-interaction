namespace TeamProject.App.Endpoints.Feedbacks.DTO
{
    public record StudentFeedbackDTO
    {
        public int CustomerScore { get; init; }

        public int EmploymentScore { get; init; }

        public string? EmploymentComment { get; init; }

        public int ProfessionalDevelopmentScore { get; init; }

        public string? ProfessionalDevelopmentComment { get; init; }

        public int CuratorScore { get; init; }

        public string? CuratorComment { get; init; }

        public int ProcessScore { get; init; }

        public string? ProcessComment { get; init; }

        public string? Feedback { get; init; }
    }
}
