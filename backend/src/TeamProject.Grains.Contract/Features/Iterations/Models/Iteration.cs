using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.Grains.Contract.Features.Iterations.Models
{
    /// <summary>
    /// Итерация проекта
    /// </summary>
    public class Iteration
    {
        /// <summary>
        /// Идентификатор итерации
        /// </summary>
        public IterationId Id { get; set; } = null!;

        /// <summary>
        /// Название
        /// </summary>
        public string Title { get; set; } = null!;

        /// <summary>
        /// Описание
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Период проведения
        /// </summary>
        public DateRange LivePeriod { get; set; } = null!;

        /// <summary>
        /// Период для оценивания участников
        /// </summary>
        public DateRange GradingPeriod { get; set; } = null!;

        /// <summary>
        /// Когда создана
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Кем создана
        /// </summary>
        public UserGuid CreatorId { get; set; } = null!;
    }
}
