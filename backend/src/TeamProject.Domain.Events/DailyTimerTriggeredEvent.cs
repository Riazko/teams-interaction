using TeamProject.Shared.EventBus;

namespace TeamProject.Domain.Events
{
    /// <summary>
    /// Событие: сработал ежедневный таймер
    /// </summary>
    public record DailyTimerTriggeredEvent : IEvent
    {
        /// <summary>
        /// Дата и время срабатывания
        /// </summary>
        public DateTime TriggeredAt { get; } = DateTime.Now;
    }
}
