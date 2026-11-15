using TeamProject.Core.Domain.Contracts;
using TeamProject.Core.Domain.Services;
using TeamProject.Domain.ValueObjects.Document;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Users.Contract.Models;
using TeamProject.Shared;

namespace TeamProject.Core.Domain.Entities
{
    public class Document : FileContainingEntity, IHasUserDetails
    {
        /*
         * В зависимости от данных в полях, документ отображается в нужной виртуальной папке:
         * 
         * 1.   В поле specialLocation записана константа SPECIAL_LOCATION_SUMMARY:
         * 1.1. В поле specialType данных нет - документ считается находящимся в корне папки "Итоги проекта";
         * 1.2. В поле specialType записана константа DOCUMENT_TYPE_REPORT - документ является отчетом по проекту (в теории, он такой один для экземпляра проекта, на практике - может быть все что угодно);
         * 1.3. В поле specialType записана константа DOCUMENT_TYPE_PRESENTATION - документ является презентацией проекта (в теории, он такой один для экземпляра проекта, на практике - может быть все что угодно).
         * 2.   В поле iterationId есть данные - документ находиться в корне папки "Результаты итерации" соответствующей итерации;
         * 3.   В поле iterationDataId есть данные - документ находиться в корне папки "Приложения итерации" соответствующей итерации;
         * 4.   В свойстве ParentId есть данные - документ считается находящимся в папке с идентификатором, указанным в этом поле;
         * 5.   Иначе документ считается находящимся в корне виртуальной файловой системы.
         * 
         * Ситуации, когда выполняется несколько перечисленных условий одновременно, возникать не должно (в теории, опять же).
         * TODO: проработать вариант разбития этой сущности на несколько (приложения к итерации, итоги проекта, и т.п.), чтобы упростить код и уменьшить вероятность ошибок.
         * Также можно создать отдельную сущность "Файл", и ссылаться в этих сущностях на нее, чтобы избежать дублирования полей в сущностях.
         * TODO: избавиться от дублирования ссылки на итерацию. Лучше сделать единое поле с идентификатором итерации, и добавить поле "тип": "результат", либо "приложение".
         * TODO: избавиться от строкового поля specialLocation, вместо него создать булевское поле isProjectResult
         * TODO: проработать вариант разбития этой сущности по типу документа: папка, файл, ссылка. Это позволит упростить код, и избежать ошибок при попытке создания новых сущностей на основе некорректных данных.
         */

        /// <summary>
        /// Специальная локация документа.
        /// В данный момент доступен единственный вариант - папка "Результаты проекта".
        /// </summary>
        private string? specialLocation = null;

        /// <summary>
        /// Специальный тип документа.
        /// В данный момент доступно два варианта - "Отчет по проекту" и "Презентация проекта".
        /// </summary>
        private string? specialType = null;

        /// <summary>
        /// В случае, если документ находится в папке "Результаты итерации", в этом поле хранится ее идентификатор
        /// </summary>
        private IterationId? iterationId = null;

        /// <summary>
        /// В случае, если документ находится в папке "Приложения итерации", в этом поле хранится ее идентификатор
        /// </summary>
        private IterationId? iterationDataId = null;

        private Document()
        {
            // EF
        }

        internal Document(UserGuid creatorId, InstanceId instanceId, string title, string? description)
        {
            Id = new DocumentId();
            CreatedAt = DateTime.UtcNow;
            CreatorId = creatorId;
            InstanceId = instanceId;
            Title = title;
            Description = description;
        }

        public DocumentId Id { get; private set; } = null!;

        /// <summary>
        /// TODO: переименовать файлы, привязанные к этому значению и удалить поле
        /// </summary>
        public int? OldId { get; private set; }

        public DateTime CreatedAt { get; private set; }

        public UserGuid CreatorId { get; private set; } = null!;

        public InstanceId InstanceId { get; private set; } = null!;

        public string Title { get; private set; } = null!;

        public string? Description { get; private set; }

        public string? Filename { get; private set; }

        public string? Link { get; private set; }

        public bool IsDirectory { get; private set; }

        public DocumentId? ParentId { get; private set; }

        /// <summary>
        /// Папка "Итоговые отчеты"
        /// </summary>
        public const string SPECIAL_LOCATION_SUMMARY = "DLSM";

        /// <summary>
        /// Тип документа: "Отчет"
        /// </summary>
        public const string DOCUMENT_TYPE_REPORT = "DTRP";

        /// <summary>
        /// Тип документа: "Презентация"
        /// </summary>
        public const string DOCUMENT_TYPE_PRESENTATION = "DTPN";

        /// <summary>
        /// Документ находится в корне виртуальной файловой системы
        /// </summary>
        public bool IsOnRootLevel
        {
            get => ParentId is null && !IsProjectResult && iterationId is null && iterationDataId is null;
        }

        /// <summary>
        /// Документ находится в папке с результатами проекта
        /// </summary>
        public bool IsProjectResult
        {
            get => ParentId is null && specialLocation == SPECIAL_LOCATION_SUMMARY;
        }

        /// <summary>
        /// Документ является итоговым отчетом по проекту
        /// </summary>
        public bool IsProjectResultReport
        {
            get => IsProjectResult && specialType == DOCUMENT_TYPE_REPORT;
        }

        /// <summary>
        /// Документ является итоговой презентацией по проекту
        /// </summary>
        public bool IsProjectResultPresentation
        {
            get => IsProjectResult && specialType == DOCUMENT_TYPE_PRESENTATION;
        }

        /// <summary>
        /// Документ находится в корне папки "Результаты итерации"
        /// </summary>
        public bool IsIterationResult()
        {
            return iterationId is not null;
        }

        /// <summary>
        /// Документ находится в корне папки "Результаты итерации" заданной итерации проекта
        /// </summary>
        public bool IsIterationResult(IterationId id)
        {
            return iterationId == id;
        }

        /// <summary>
        /// Документ находится в корне папки "Приложения итерации" заданной итерации проекта
        /// </summary>
        public bool IsIterationApplication(IterationId id)
        {
            return iterationDataId == id;
        }

        /// <summary>
        /// Получить идентификатор итерации, к которой прикреплен документ
        /// </summary>
        public IterationId? GetIterationId()
        {
            if (ParentId is null)
            {
                if (iterationId is not null)
                {
                    return iterationId;
                }

                if (iterationDataId is not null)
                {
                    return iterationDataId;
                }
            }

            return null;
        }

        public Document SetTitleAndDescription(string title, string? description)
        {
            Title = title;
            Description = description;

            return this;
        }

        /// <summary>
        /// Переместить документ в корень папки "Результаты проекта"
        /// </summary>
        public Document MoveToTheProjectResultsFolder()
        {
            specialLocation = SPECIAL_LOCATION_SUMMARY;
            ParentId = null;

            return this;
        }

        /// <summary>
        /// Пометить документ как отчет по проекту
        /// </summary>
        public Document MarkAsTheProjectReport()
        {
            if (IsDirectory)
            {
                throw new InvalidOperationException("Directories cannot be the project report");
            }

            //if (string.IsNullOrEmpty(Filename))
            //{
            //    throw new InvalidOperationException("Links cannot be the project report");
            //}

            MoveToTheProjectResultsFolder();

            specialType = DOCUMENT_TYPE_REPORT;

            return this;
        }

        /// <summary>
        /// Пометить документ как презентацию проекта
        /// </summary>
        public Document MarkAsTheProjectPresentation()
        {
            if (IsDirectory)
            {
                throw new InvalidOperationException("Directories cannot be the project presentation");
            }

            //if (string.IsNullOrEmpty(Filename))
            //{
            //    throw new InvalidOperationException("Links cannot be the project report");
            //}

            MoveToTheProjectResultsFolder();

            specialType = DOCUMENT_TYPE_PRESENTATION;

            return this;
        }

        /// <summary>
        /// Переместить документ в корень папки "Результаты итерации"
        /// </summary>
        public Document MoveToTheIterationResultsFolder(IterationId id)
        {
            iterationId = id;
            ParentId = null;

            specialLocation = null;
            specialType = null;

            return this;
        }

        /// <summary>
        /// Переместить документ в корень папки "Приложения итерации"
        /// </summary>
        public Document MoveToTheIterationAttachmentsFolder(IterationId id)
        {
            iterationDataId = id;
            ParentId = null;

            specialLocation = null;
            specialType = null;

            return this;
        }

        /// <summary>
        /// Переместить документ в пользовательскую папку
        /// </summary>
        public Document MoveToTheFolder(DocumentId directoryId)
        {
            ParentId = directoryId;

            specialLocation = null;
            specialType = null;
            iterationId = null;
            iterationDataId = null;

            return this;
        }

        /// <summary>
        /// Сделать документ папкой
        /// </summary>
        public Document MakeDirectory()
        {
            IsDirectory = true;

            return this;
        }

        private string GetRelativePath() => Path.Combine("documents", "docs", Id.ToString().ToLower());

        public string GetFilePath(string rootPath) => Path.Combine(rootPath, GetRelativePath());

        [Obsolete]
        public string GetLegacyFilePath(string rootPath)
        {
            if (!OldId.HasValue)
            {
                throw new InvalidOperationException("Old document id is null");
            }

            return Path.Combine(rootPath, "documents", "docs", OldId.Value.ToString());
        }

        /// <summary>
        /// Сделать документ файлом
        /// </summary>
        public Document MakeFile(string filename, byte[] content)
        {
            IsDirectory = false;
            Filename = filename;
            Link = null;

            AddFileForCreation(GetRelativePath(), content);

            return this;
        }

        /// <summary>
        /// Сделать документ ссылкой
        /// </summary>
        public Document MakeLink(string link)
        {
            IsDirectory = false;
            Filename = null;
            Link = link;

            return this;
        }

        public bool IsFile => !IsDirectory && string.IsNullOrEmpty(Link) && !string.IsNullOrEmpty(Filename);

        public bool IsLink => !IsDirectory && !string.IsNullOrEmpty(Link) && string.IsNullOrEmpty(Filename);

        public void ChangeLinkUrl(string url)
        {
            if (!IsLink)
            {
                throw new InvalidOperationException("Document is not a link");
            }
            Link = url;
        }

        public string GetUrlForShowcaseSite(string baseUrl) => $"{baseUrl}/api/showcase/files/{Id.Value}/download";

        private IUserDetailsAccessor? userDetailsAccessor;

        public void InjectService(IUserDetailsAccessor userDetailsAccessor) => this.userDetailsAccessor = userDetailsAccessor;

        /// <summary>
        /// Получить сведения о создателе документа
        /// </summary>
        public async Task<PersonDetails> GetCreatorAsync(CancellationToken cancellationToken = default)
        {
            if (userDetailsAccessor is null)
            {
                throw new InvalidOperationException("Модуль \"Пользователи\" не инициализирован");
            }

            return await userDetailsAccessor.GetAsync(CreatorId, cancellationToken);
        }
    }
}
