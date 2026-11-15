namespace TeamProject.Domain.Events
{
    /// <summary>
    /// Событие: из внешнего источника получены данные об образовательной программе
    /// </summary>
    public record ProgramReceived
    {
        public int Id { get; init; }

        public string Code { get; init; } = null!;

        public string Title { get; init; } = null!;

        public string UUID { get; init; } = null!;

        public string? HeadUserName { get; init; }

        public IEnumerable<string> HeadDeputyUserNames { get; init; } = null!;
    }
}
