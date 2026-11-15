using TeamProject.Domain.ValueObjects.EduProgram;
using TeamProject.Domain.ValueObjects.Organization;
using TeamProject.Domain.ValueObjects.Period;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Projects.Contract.Events;
using TeamProject.Shared;

namespace TeamProject.Projects.Domain.Entities
{
    public class ProjectEntity : Entity
    {
        private ProjectEntity() { }

        public static ProjectEntity Create(ProjectId id, EduPeriod period, string title, ProjectKind projectKind, ProjectPassportNumber passportNumber, OrganizationId customerOrgId, OrganizationName customerOrgTitle)
        {
            var entity = new ProjectEntity()
            {
                Id = id,
                CreatedAt = DateTime.UtcNow,
                Title = title,
                EduYear = period.Year,
                EduTerm = period.Term,
                Kind = projectKind,
                PassportNumber = passportNumber,
                CustomerOrganizationId = customerOrgId,
                CustomerOrganizationTitle = customerOrgTitle,
            };
            return entity;
        }

        /// <summary>
        /// Идентификатор
        /// </summary>
        public ProjectId Id { get; private set; } = null!;

        /// <summary>
        /// Дата и время создания
        /// </summary>
        public DateTime CreatedAt { get; private set; }

        /// <summary>
        /// Дата и время последнего обновления
        /// </summary>
        public DateTime? UpdatedAt { get; private set; }

        /// <summary>
        /// Учебный год
        /// </summary>
        public EduYear EduYear { get; private set; } = null!;

        /// <summary>
        /// Номер семестра в учебном году
        /// </summary>
        public EduTerm EduTerm { get; private set; } = null!;

        public void SetEduPeriod(EduPeriod eduPeriod)
        {
            if (!eduPeriod.Year.Equals(EduYear) || !eduPeriod.Term.Equals(EduTerm))
            {
                EduYear = eduPeriod.Year;
                EduTerm = eduPeriod.Term;
                AddDomainEvent(new ProjectEduPeriodChanged(Id, eduPeriod));
            }
        }

        /// <summary>
        /// Тип проекта
        /// </summary>
        public ProjectKind Kind { get; private set; } = null!;

        public void SetKind(ProjectKind kind)
        {
            if (kind.Equals(Kind)) return;

            Kind = kind;
            AddDomainEvent(new ProjectKindChanged(Id, Kind));
        }

        /// <summary>
        /// Номер паспорта проекта
        /// </summary>
        public ProjectPassportNumber PassportNumber { get; private set; } = null!;

        public void SetPassportNumber(ProjectPassportNumber passportNumber)
        {
            if (passportNumber.Equals(PassportNumber)) return;

            PassportNumber = passportNumber;
            AddDomainEvent(new ProjectPassportNumberChanged(Id, PassportNumber));
        }

        /// <summary>
        /// Название проекта
        /// </summary>
        public string Title { get; private set; } = null!;

        public void SetTitle(string title)
        {
            if (title.Equals(Title)) return;

            Title = title;
            AddDomainEvent(new ProjectTitleChanged(Id, Title));
        }

        /// <summary>
        /// Описание проекта
        /// </summary>
        public string? Description { get; private set; }

        public void SetDescription(string? description) => Description = description;

        /// <summary>
        /// Цель проекта
        /// </summary>
        public string? Goal { get; private set; }

        public void SetGoal(string? goal) => Goal = goal;

        /// <summary>
        /// Результаты проекта
        /// </summary>
        public string? Result { get; private set; }

        public void SetResult(string? result) => Result = result;

        /// <summary>
        /// Критерии оценивания
        /// </summary>
        public string? Criteria { get; private set; }

        public void SetCriteria(string? criteria) => Criteria = criteria;

        /// <summary>
        /// Эксперты
        /// </summary>
        public string? Experts { get; private set; }

        public void SetExperts(string? experts) => Experts = experts;

        /// <summary>
        /// Идентификатор организации-заказчика
        /// </summary>
        public OrganizationId CustomerOrganizationId { get; private set; } = null!;

        [Obsolete("Идентификатор организации заказчика согласно бизнес-логике меняться не должен")]
        public void SetCustomerOrganizationId(OrganizationId customerOrganizationId) => CustomerOrganizationId = customerOrganizationId;

        /// <summary>
        /// Организация - заказчик проекта
        /// </summary>
        public OrganizationName CustomerOrganizationTitle { get; private set; } = null!;

        public void SetCustomerOrganizationTitle(OrganizationName organizationTitle)
        {
            if (organizationTitle.Equals(CustomerOrganizationTitle)) return;

            CustomerOrganizationTitle = organizationTitle;
            AddDomainEvent(new ProjectCustomerOrgChanged(Id, CustomerOrganizationTitle));
        }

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

        public void SetCustomer(UserGuid userGuid, string fullName, EmailAddress? emailAddress, PhoneNumber? phoneNumber)
        {
            CustomerUserGuid = userGuid;
            CustomerPersonName = fullName;
            CustomerPersonEmail = emailAddress;
            CustomerPersonPhone = phoneNumber;
        }

        public void RemoveCustomer()
        {
            CustomerUserGuid = null;
            CustomerPersonName = null;
            CustomerPersonEmail = null;
            CustomerPersonPhone = null;
        }

        /// <summary>
        /// Приложения к проекту
        /// </summary>
        public IReadOnlyCollection<ProjectAttachmentEntity> Attachments => attachments.AsReadOnly();

        private readonly List<ProjectAttachmentEntity> attachments = [];

        public void SetAttachments(IEnumerable<ProjectAttachmentEntity> newAttachments)
        {
            attachments.Clear();
            attachments.AddRange(newAttachments);
        }

        /// <summary>
        /// Идентификатор учетки внешнего куратора
        /// </summary>
        public UserGuid? ExternalCuratorUserGuid { get; private set; }

        public void SetExternalCuratorPersonGuid(UserGuid? externalCuratorPersonGuid)
        {
            if (externalCuratorPersonGuid == ExternalCuratorUserGuid) return;

            ExternalCuratorUserGuid = externalCuratorPersonGuid;
            AddDomainEvent(new ProjectExternalCuratorChanged(Id, ExternalCuratorUserGuid));
        }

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

        public void SetCategories(ProjectCategories categories)
        {
            if (Categories == categories) return;

            IsDigital = categories.HasFlag(ProjectCategories.Digital);
            IsSocial = categories.HasFlag(ProjectCategories.Social);
            IsUmnots = categories.HasFlag(ProjectCategories.Umnots);
            IsDevelopment = categories.HasFlag(ProjectCategories.Development);

            AddDomainEvent(new ProjectCategoriesChanged(Id, Categories));
        }

        private readonly List<ProjectThematicGroupEntity> thematicGroups = [];

        /// <summary>
        /// Тематические группы проекта
        /// </summary>
        public IReadOnlyCollection<ProjectThematicGroupEntity> ThematicGroups => thematicGroups.AsReadOnly();

        /// <summary>
        /// Добавить или обновить тематическую группу
        /// </summary>
        public void AddOrUpdateThematicGroup(ThematicGroupId id, ProgramId programId, bool isMain, ProjectLevel level, ProjectCategory category, string shortTitle, string titleForDiploma)
        {
            var tGroup = thematicGroups.SingleOrDefault(x => x.Id == id);

            if (tGroup is not null)
            {
                tGroup.SetProgramId(programId);
                tGroup.SetIsMain(isMain);
                tGroup.SetProjectLevel(level);
                tGroup.SetCategory(category);
                tGroup.SetShortTitle(shortTitle);
                tGroup.SetTitleForDiploma(titleForDiploma);
            }
            else
            {
                thematicGroups.Add(new ProjectThematicGroupEntity(id, Id, programId, isMain, level, category, shortTitle, titleForDiploma));
                AddDomainEvent(new ProjectThematicGroupCreated(Id, id, programId, isMain));
            }
        }

        /// <summary>
        /// Удалить тематическую группу
        /// </summary>
        public void RemoveThematicGroup(ThematicGroupId id)
        {
            var entity = thematicGroups.SingleOrDefault(x => x.Id == id);

            if (entity is not null)
            {
                thematicGroups.Remove(entity);
                AddDomainEvent(new ProjectThematicGroupDeleted(Id, entity.Id));
            }
        }

        /// <summary>
        /// Найти и вернуть тематическую группу проекта с заданному идентификатором
        /// </summary>
        public ProjectThematicGroupEntity GetThematicGroupById(ThematicGroupId id) => thematicGroups.Single(x => x.Id == id);

        public void SetThematicGroupDescription(ThematicGroupId id, string? description) => GetThematicGroupById(id).SetDescription(description);
        public void SetThematicGroupResult(ThematicGroupId id, string? result) => GetThematicGroupById(id).SetResult(result);
        public void SetThematicGroupCriteria(ThematicGroupId id, string? criteria) => GetThematicGroupById(id).SetCriteria(criteria);
        public void SetThematicGroupExperts(ThematicGroupId id, string? experts) => GetThematicGroupById(id).SetExperts(experts);
        public void SetThematicGroupCompetences(ThematicGroupId id, string? competences) => GetThematicGroupById(id).SetCompetences(competences);
        public void SetThematicGroupResources(ThematicGroupId id, IEnumerable<ProjectResource> resources) => GetThematicGroupById(id).SetResources(resources);
        public void SetThematicGroupCompetencyBasedRoles(ThematicGroupId id, IEnumerable<string> roles) => GetThematicGroupById(id).SetCompetencyBasedRoles(roles);

        private readonly List<ProjectExpertEntity> projectExperts = [];

        /// <summary>
        /// Эксперты проекта
        /// </summary>
        public IReadOnlyCollection<ProjectExpertEntity> ProjectExperts => projectExperts.AsReadOnly();

        //private bool isExpertListChanged = false;

        public void AddExpert(UserGuid personId, string personName, OrganizationId organizationId, OrganizationName organizationName, EmailAddress? email, PhoneNumber? phone)
        {
            projectExperts.Add(new ProjectExpertEntity(Id, personId, personName, organizationId, organizationName, email, phone));
            AddDomainEvent(new ProjectExpertCreated(Id, personId));
        }

        public void RemoveExpert(UserGuid personId)
        {
            var expert = ProjectExperts.SingleOrDefault(x => x.PersonId == personId);

            if (expert is not null)
            {
                projectExperts.Remove(expert);
                AddDomainEvent(new ProjectExpertDeleted(Id, personId));
            }
        }

        public void UpdateExpertOrganizationTitle(OrganizationId organizationId, OrganizationName organizationName)
        {
            foreach (var expert in ProjectExperts)
            {
                if (expert.OrganizationId == organizationId)
                {
                    expert.SetOrganizationName(organizationName);

                    if (expert.IsChanged)
                    {
                        AddDomainEvent(new ProjectExpertChanged(Id, expert.PersonId));
                    }
                }
            }
        }

        public void UpdateExpertPerson(UserGuid personId, string fullname, EmailAddress? emailAddress, PhoneNumber? phoneNumber)
        {
            foreach (var expert in ProjectExperts)
            {
                if (expert.PersonId == personId)
                {
                    expert.SetPersonName(fullname);
                    expert.SetEmailAddress(emailAddress);
                    expert.SetPhoneNumber(phoneNumber);

                    if (expert.IsChanged)
                    {
                        AddDomainEvent(new ProjectExpertChanged(Id, expert.PersonId));
                    }
                }
            }
        }

        //private void AddProjectExpertsChangedEventOnlyOnce()
        //{
        //    if (isExpertListChanged) return;

        //    isExpertListChanged = true;
        //    AddDomainEvent(new ProjectExpertsChanged(Id, []));
        //}

        /// <summary>
        /// Образовательная программа дополнительной профессиональной подготовки (ну или что то подобное, "ОП ДПП" аббревиатура)
        /// </summary>
        public ProjectExtraProgramEntity? ExtraProgram { get; private set; }

        public void SetExtraProgram(int programId, string code, string name)
        {
            if (ExtraProgram is null)
            {
                ExtraProgram = new ProjectExtraProgramEntity(Id, programId, code, name);

                AddDomainEvent(new ProjectExtraProgramChanged(Id, new ProjectExtraProgramChanged.ExtraProgramDTO(programId, code, name)));
            }
            else if (ExtraProgram.ProgramId != programId || ExtraProgram.Code != code || ExtraProgram.Name != name)
            {
                ExtraProgram = new ProjectExtraProgramEntity(Id, programId, code, name);

                AddDomainEvent(new ProjectExtraProgramChanged(Id, new ProjectExtraProgramChanged.ExtraProgramDTO(programId, code, name)));
            }
        }

        public void RemoveExtraProgram()
        {
            if (ExtraProgram is not null)
            {
                ExtraProgram = null;

                AddDomainEvent(new ProjectExtraProgramChanged(Id, null));
            }
        }
    }
}
