using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.Modules.Teachers.Contract.Models
{
    /// <summary>
    /// Данные преподавателя из РУНП
    /// </summary>
    [GenerateSerializer]
    public record Teacher
    {
        [Id(0)]
        public TeacherKey Id { get; init; } = null!;

        /// <summary>
        /// Фамилия
        /// </summary>
        [Id(1)]
        public string LastName { get; init; } = null!;

        /// <summary>
        /// Имя
        /// </summary>
        [Id(2)]
        public string FirstName { get; init; } = null!;

        /// <summary>
        /// Отчество
        /// </summary>
        [Id(3)]
        public string? MiddleName { get; init; } = null!;

        /// <summary>
        /// Дата рождения
        /// </summary>
        [Id(4)]
        public DateOnly BirthDate { get; init; }

        /// <summary>
        /// Единый идентификатор учетной записи
        /// </summary>
        [Id(5)]
        public UserGuid? UserId { get; init; }

        /// <summary>
        /// UserPrincipalName учетной записи из Active Directory
        /// </summary>
        [Id(6)]
        public string? UserPrincipalName { get; init; }
    }
}
