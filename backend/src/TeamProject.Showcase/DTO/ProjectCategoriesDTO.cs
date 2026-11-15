namespace TeamProject.Showcase.DTO
{
    internal record ProjectCategoriesDTO
    {
        public bool IsDigital { get; init; }
        public bool IsSocial { get; init; }
        public bool IsUmnots { get; init; }
        public bool IsDevelopment { get; init; }
    }
}
