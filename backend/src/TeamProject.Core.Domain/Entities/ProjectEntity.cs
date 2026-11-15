using TeamProject.Core.Domain.Contracts;
using TeamProject.Core.Domain.Services;
using TeamProject.Domain.ValueObjects.Organization;
using TeamProject.Domain.ValueObjects.Period;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Users.Contract.Models;

namespace TeamProject.Core.Domain.Entities
{
    public class ProjectEntity : IHasUserDetails
    {
        public ProjectId Id { get; private set; } = null!;

        /// <summary>
        /// Учебный год
        /// </summary>
        public EduYear EduYear { get; private set; } = null!;

        /// <summary>
        /// Номер семестра в учебном году
        /// </summary>
        public EduTerm EduTerm { get; private set; } = null!;

        /// <summary>
        /// Тип проекта
        /// </summary>
        public ProjectKind Kind { get; private set; } = null!;

        /// <summary>
        /// Номер паспорта проекта
        /// </summary>
        public ProjectPassportNumber PassportNumber { get; private set; } = null!;

        /// <summary>
        /// Название проекта
        /// </summary>
        public string Title { get; private set; } = null!;

        /// <summary>
        /// Описание проекта
        /// </summary>
        public string? Description { get; private set; }

        /// <summary>
        /// Цель проекта
        /// </summary>
        public string? Goal { get; private set; }

        /// <summary>
        /// Результаты проекта
        /// </summary>
        public string? Result { get; private set; }

        /// <summary>
        /// Критерии оценивания
        /// </summary>
        public string? Criteria { get; private set; }

        /// <summary>
        /// Эксперты
        /// </summary>
        public string? Experts { get; private set; }

        /// <summary>
        /// Идентификатор организации-заказчика
        /// </summary>
        public OrganizationId CustomerOrganizationId { get; private set; } = null!;

        /// <summary>
        /// Идентификатор пользователя-контактного лица от заказчика в lk-user
        /// </summary>
        public UserGuid? CustomerUserGuid { get; private set; }

        /// <summary>
        /// Контактное лицо от заказчика
        /// </summary>
        public string? CustomerPersonName { get; private set; }

        /// <summary>
        /// Адрес электронной почты контактного лица от заказчика
        /// </summary>
        public EmailAddress? CustomerPersonEmail { get; private set; }

        /// <summary>
        /// Номер телефона контактного лица от заказчика
        /// </summary>
        public PhoneNumber? CustomerPersonPhone { get; private set; }

        /// <summary>
        /// Организация - заказчик проекта
        /// </summary>
        public OrganizationName CustomerOrganizationTitle { get; private set; } = null!;

        /// <summary>
        /// Идентификатор учетки внешнего куратора
        /// </summary>
        public UserGuid? ExternalCuratorId { get; private set; }

        /// <summary>
        /// Проект цифрового развития
        /// </summary>
        public bool IsDigital { get; private set; }

        /// <summary>
        /// Социально значимый проект
        /// </summary>
        public bool IsSocial { get; private set; }

        /// <summary>
        /// Проект УМНОЦ
        /// </summary>
        public bool IsUmnots { get; private set; }

        /// <summary>
        /// Проект устойчивого развития
        /// </summary>
        public bool IsDevelopment { get; private set; }

        /// <summary>
        /// Категории проекта
        /// </summary>
        public ProjectCategories Categories
        {
            get
            {
                ProjectCategories categories = ProjectCategories.None;

                if (IsDigital) categories |= ProjectCategories.Digital;
                if (IsSocial) categories |= ProjectCategories.Social;
                if (IsUmnots) categories |= ProjectCategories.Umnots;
                if (IsDevelopment) categories |= ProjectCategories.Development;

                return categories;
            }
        }

        public record ProjectAttachmentEntity(int Id, string Name, Uri Link);

        /// <summary>
        /// Приложения к проекту
        /// </summary>
        public IReadOnlyCollection<ProjectAttachmentEntity> Attachments => attachments.AsReadOnly();

        private readonly List<ProjectAttachmentEntity> attachments = [];


        private readonly List<ThematicGroup> thematicGroups = [];

        public IReadOnlyCollection<ThematicGroup> ThematicGroups => thematicGroups.AsReadOnly();

        private IUserDetailsAccessor? userDetailsAccessor;

        public void InjectService(IUserDetailsAccessor userDetailsAccessor) => this.userDetailsAccessor = userDetailsAccessor;

        /// <summary>
        /// Получить сведения о контактном лице со стороны заказчика
        /// </summary>
        public async Task<PersonDetails> GetCustomerAsync(CancellationToken cancellationToken = default)
        {
            if (userDetailsAccessor is null)
            {
                throw new InvalidOperationException("Модуль \"Пользователи\" не инициализирован");
            }

            if (CustomerUserGuid is not null)
            {
                return await userDetailsAccessor.GetAsync(CustomerUserGuid, cancellationToken);
            }
            else
            {
                throw new InvalidOperationException("Идентификатор пользователя не указан");
            }
        }

        /// <summary>
        /// Получить сведения о внешнем кураторе
        /// </summary>
        public async Task<PersonDetails> GetExternalCuratorAsync(CancellationToken cancellationToken = default)
        {
            if (userDetailsAccessor is null)
            {
                throw new InvalidOperationException("Модуль \"Пользователи\" не инициализирован");
            }

            if (ExternalCuratorId is not null)
            {
                return await userDetailsAccessor.GetAsync(ExternalCuratorId, cancellationToken);
            }
            else
            {
                throw new InvalidOperationException("Идентификатор пользователя не указан");
            }
        }
    }
}
