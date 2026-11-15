using TeamProject.Domain.ValueObjects.GitLab;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.Modules.Users.Grains.Person
{
    [GenerateSerializer]
    internal class PersonState
    {
        [Id(0)]
        public int Id { get; set; }

        /// <summary>
        /// ФИО
        /// </summary>
        [Id(1)]
        public string FullName { get; set; } = null!;

        [Id(2)]
        public AccountName Account { get; set; } = null!;

        /// <summary>
        /// Имя файла с фотографией или аватаркой
        /// </summary>
        /// <remarks>
        /// Только имя файла с расширением, без относительного или абсолютного пути к нему<br/>
        /// Например, <i>ivanpetrov15.jpg</i>
        /// </remarks>
        [Id(3)]
        public string? AvatarFileName { get; set; }

        /// <summary>
        /// Контактный email (редактируемый в профиле)
        /// </summary>
        [Id(4)]
        public EmailAddress? EmailAddress { get; set; }

        /// <summary>
        /// Контактный телефон (редактируемый в профиле)
        /// </summary>
        [Id(5)]
        public PhoneNumber? PhoneNumber { get; set; }

        /// <summary>
        /// Идентификатор учетной записи в GitLab
        /// </summary>
        [Id(6)]
        public GitLabUserId? GitLabId { get; set; }

        /// <summary>
        /// Идентификатор преподавателя в РУНП
        /// </summary>
        [Id(7)]
        public TeacherKey? TeacherKey { get; set; }

        /// <summary>
        /// Дата-время закрытия рекламного объявления
        /// </summary>
        [Id(8)]
        public DateTime? AdvertClosedAt { get; set; }

        /// <summary>
        /// Дата-время закрытия окна подключения телеграм бота
        /// </summary>
        [Id(9)]
        public DateTime? BotModalClosedAt { get; set; }

        /// <summary>
        /// Внешний email (нередактируемый и невидимый, только для интеграций)
        /// </summary>
        [Id(10)]
        public EmailAddress? ExternalEmailAddress { get; set; }

        /// <summary>
        /// Внешний пользователь
        /// </summary>
        [Id(11)]
        public bool IsExternal { get; set; }

        /// <summary>
        /// Разрешения пользователя
        /// </summary>
        [Id(12)]
        public UserPermissions Permissions { get; set; }

        /// <summary>
        /// Дата и время последнего обновления
        /// </summary>
        [Id(13)]
        public DateTime? UpdatedAt { get; set; }
    }
}
