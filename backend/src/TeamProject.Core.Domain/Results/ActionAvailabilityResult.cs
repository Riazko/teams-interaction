namespace TeamProject.Core.Domain.Results
{
    public class ActionAvailabilityResult
    {
        public bool IsAvailable { get; }
        public string[] Reasons { get; }

        private ActionAvailabilityResult(bool isAvailable, string[] reasons)
        {
            IsAvailable = isAvailable;
            Reasons = reasons ?? [];
        }

        public static ActionAvailabilityResult Available() => new(true, []);

        public static ActionAvailabilityResult Unavailable(params string[] reasons) => new(false, reasons);

        /// <summary>
        /// Позволяет использовать в логических выражениях: if (result) { ... }
        /// </summary>
        public static implicit operator bool(ActionAvailabilityResult result) => result.IsAvailable;
    }
}
