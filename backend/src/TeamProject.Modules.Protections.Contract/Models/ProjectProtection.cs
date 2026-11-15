using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.Modules.Protections.Contract.Models
{
    [GenerateSerializer]
    public class ProjectProtection
    {
        [Id(0)]
        public DateTime CreatedAt { get; set; }

        [Id(1)]
        public UserGuid CreatorId { get; set; } = null!;

        /// <summary>
        /// Дата проведения защиты проекта
        /// </summary>
        [Id(2)]
        public DateOnly Date { get; set; }

        /// <summary>
        /// Время проведения защиты проекта
        /// </summary>
        [Id(3)]
        public TimeRange TimeRange { get; set; } = null!;

        /// <summary>
        /// Признак онлайн-защиты
        /// </summary>
        [Id(4)]
        public bool Online { get; set; }

        /// <summary>
        /// Место проведения защиты проекта
        /// </summary>
        [Id(5)]
        public string Location { get; set; } = null!;

        /// <summary>
        /// Примечание
        /// </summary>
        [Id(6)]
        public string? Comment { get; set; }
    }
}
