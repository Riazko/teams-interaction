using TeamProject.Domain.ValueObjects.EduProgram;
using TeamProject.Domain.ValueObjects.Organization;
using TeamProject.Domain.ValueObjects.Period;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.Projects.Contract.Models
{
    public record Project
    {
        /// <summary>
        /// Идентификатор
        /// </summary>
        public ProjectId Id { get; init; } = null!;

        /// <summary>
        /// Учебный период
        /// </summary>
        public EduPeriod EduPeriod { get; init; } = null!;

        /// <summary>
        /// Тип проекта
        /// </summary>
        public ProjectKind Kind { get; init; } = null!;

        /// <summary>
        /// Номер паспорта проекта
        /// </summary>
        public ProjectPassportNumber PassportNumber { get; init; } = null!;

        /// <summary>
        /// Название проекта
        /// </summary>
        public string Title { get; init; } = null!;

        /// <summary>
        /// Описание проекта
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// Цель проекта
        /// </summary>
        public string? Goal { get; init; }

        /// <summary>
        /// Результаты проекта
        /// </summary>
        public string? Result { get; init; }

        /// <summary>
        /// Критерии оценивания
        /// </summary>
        public string? Criteria { get; init; }

        /// <summary>
        /// Эксперты
        /// </summary>
        public string? Experts { get; init; }

        /// <summary>
        /// Заказчик проекта
        /// </summary>
        public ProjectCustomer Customer { get; init; } = null!;

        /// <summary>
        /// Приложения к проекту
        /// </summary>
        public IReadOnlyCollection<ProjectAttachment> Attachments { get; init; } = null!;

        /// <summary>
        /// Идентификатор внешнего куратора
        /// </summary>
        public ProjectPerson? ExternalCurator { get; init; }

        /// <summary>
        /// Категории проекта
        /// </summary>
        public ProjectCategories Categories { get; init; }

        /// <summary>
        /// Все тематические группы проекта
        /// </summary>
        public IReadOnlyCollection<ProjectThematicGroup> ThematicGroups { get; init; } = null!;

        /// <summary>
        /// Эксперты проекта
        /// </summary>
        public IReadOnlyCollection<ProjectExpert> ProjectExperts { get; init; } = null!;

        /// <summary>
        /// ОП ДПП
        /// </summary>
        public ProjectExtraProgram? ExtraProgram { get; init; }


        //----------------------------- Вычисляемые данные  -----------------------------//

        /// <summary>
        /// Назначен внешний куратор
        /// </summary>
        public bool HasExternalCurator => ExternalCurator is not null;

        //----------------------------- Дочерние сущности  -----------------------------//

        /// <summary>
        /// Приложение к проекту
        /// </summary>
        /// <param name="Id">Идентификатор</param>
        /// <param name="Name">Имя файла</param>
        /// <param name="Link">Ссылка</param>
        public record ProjectAttachment(int Id, string Name, Uri Link);

        /// <summary>
        /// Заказчик проекта
        /// </summary>
        /// <param name="OrganizationName">Организация</param>
        /// <param name="Person">Контактное лицо</param>
        public record ProjectCustomer(OrganizationId OrganizationId, OrganizationName OrganizationName, ProjectPerson? Person);

        /// <summary>
        /// Контактное лицо от заказчика
        /// </summary>
        /// <param name="Id">Идентификатор</param>
        /// <param name="FullName">ФИО</param>
        /// <param name="EmailAddress">Адрес электронной почты</param>
        /// <param name="PhoneNumber">Номер телефона</param>
        public record ProjectPerson(UserGuid Id, string FullName, EmailAddress? EmailAddress, PhoneNumber? PhoneNumber);

        /// <summary>
        /// Тематическая группа проекта
        /// </summary>
        public record ProjectThematicGroup
        {
            /// <summary>
            /// Идентификатор тематической группы проекта
            /// </summary>
            public ThematicGroupId Id { get; init; } = null!;

            /// <summary>
            /// Идентификатор образовательной программы
            /// </summary>
            public ProgramId ProgramId { get; init; } = null!;

            /// <summary>
            /// Признак основной программы проекта
            /// </summary>
            public bool IsMain { get; init; }

            /// <summary>
            /// Уровень сложности проекта
            /// </summary>
            public ProjectLevel Level { get; init; } = null!;

            /// <summary>
            /// Категория проекта (по виду работ)
            /// </summary>
            public ProjectCategory Category { get; init; } = null!;

            /// <summary>
            /// Краткое название проекта (может отличаться от названия родительского проекта)
            /// </summary>
            public string ShortTitle { get; init; } = null!;

            /// <summary>
            /// Название проекта для диплома (может отличаться от названия родительского проекта)
            /// </summary>
            public string TitleForDiploma { get; init; } = null!;

            /// <summary>
            /// Описание проекта
            /// </summary>
            public string? Description { get; init; }

            /// <summary>
            /// Результаты проекта
            /// </summary>
            public string? Result { get; init; }

            /// <summary>
            /// Критерии оценивания
            /// </summary>
            public string? Criteria { get; init; }

            /// <summary>
            /// Эксперты
            /// </summary>
            public string? Experts { get; init; }

            /// <summary>
            /// Формируемые компетенции
            /// </summary>
            public string? Competences { get; init; }

            /// <summary>
            /// Ресурсы
            /// </summary>
            public IReadOnlyCollection<ProjectThematicGroupResource> Resources { get; init; } = null!;

            /// <summary>
            /// Компетентностные роли
            /// </summary>
            public IReadOnlyCollection<string> CompetencyBasedRoles { get; init; } = null!;
        }

        /// <summary>
        /// Ресурс
        /// </summary>
        /// <param name="Name">Название</param>
        /// <param name="Description">Описание</param>
        public record ProjectThematicGroupResource(string Name, string? Description);

        /// <summary>
        /// Эксперт проекта
        /// </summary>
        /// <param name="PersonId">Идентификатор персоны</param>
        /// <param name="OrganizationName">Название организации</param>
        /// <param name="EmailAddress">Адрес электронной почты</param>
        /// <param name="PhoneNumber">Номер телефона</param>
        public record ProjectExpert(UserGuid PersonId, string PersonName, OrganizationId OrganizationId, OrganizationName OrganizationName, EmailAddress? EmailAddress, PhoneNumber? PhoneNumber);

        /// <summary>
        /// ОП ДПП
        /// </summary>
        public record ProjectExtraProgram(int Id, string Code, string Name);
    }
}
