using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.Results;
using TeamProject.Domain.ValueObjects.Document;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.Core.Domain.Entities
{
    public partial class ProjectInstance
    {
        private readonly List<Document> documents = [];

        /// <summary>
        /// Все документы
        /// </summary>
        public IReadOnlyCollection<Document> Documents => documents.AsReadOnly();

        /// <summary>
        /// Загружен отчет по проекту?
        /// </summary>
        public bool HasProjectReport()
        {
            return documents.Any(doc => doc.IsProjectResultReport);
        }

        public Document GetProjectReport()
        {
            return documents.First(doc => doc.IsProjectResultReport);
        }

        /// <summary>
        /// Загружена презентация проекта?
        /// </summary>
        public bool HasProjectPresentation()
        {
            return documents.Any(doc => doc.IsProjectResultPresentation);
        }

        public Document GetProjectPresentation()
        {
            return documents.First(doc => doc.IsProjectResultPresentation);
        }

        /// <summary>
        /// Проверка существования документа (папки/ссылки/файла)
        /// </summary>
        public bool IsExist(DocumentId documentId)
        {
            return documents.Any(x => x.Id == documentId);
        }

        /// <summary>
        /// Является ли документ с заданным идентификатором папкой?
        /// </summary>
        public bool IsDirectory(DocumentId documentId)
        {
            return documents.Single(x => x.Id == documentId).IsDirectory;
        }

        /// <summary>
        /// Настройки получения документов
        /// </summary>
        [Flags]
        public enum DocumentsGettingOptions
        {
            /// <summary>
            /// Получить документы рекурсивно из всех вложенных папок
            /// </summary>
            Recursive = 1,

            /// <summary>
            /// Не возвращать папки
            /// </summary>
            ExcludeFolders = 2,
        }

        public IEnumerable<Document> GetDocumentsFromTheRootFolder()
        {
            return documents.Where(x => x.IsOnRootLevel);
        }

        public IEnumerable<Document> GetDocumentsFromTheFolder(DocumentId parentFolderId)
        {
            return documents.Where(x => x.ParentId == parentFolderId);
        }

        /// <summary>
        /// Получить документы из папки результатов проекта
        /// </summary>
        public IEnumerable<Document> GetDocumentsFromTheProjectResultFolder(DocumentsGettingOptions options = 0)
        {
            return GetDocumentsInternal(documents.Where(doc => doc.IsProjectResult), options);
        }

        /// <summary>
        /// Получить документы из папки результатов итерации
        /// </summary>
        public IEnumerable<Document> GetDocumentsFromTheIterationResultFolder(IterationId iterationId, DocumentsGettingOptions options = 0)
        {
            return GetDocumentsInternal(documents.Where(doc => doc.IsIterationResult(iterationId)), options);
        }

        public IEnumerable<Document> GetDocumentsFromTheIterationAttachFolder(IterationId iterationId)
        {
            return documents.Where(doc => doc.IsIterationApplication(iterationId));
        }

        private IEnumerable<Document> GetDocumentsInternal(IEnumerable<Document> parentDocuments, DocumentsGettingOptions options)
        {
            if (options.HasFlag(DocumentsGettingOptions.Recursive))
            {
                var result = new List<Document>();

                result.AddRange(parentDocuments);

                foreach (var rootDoc in parentDocuments)
                {
                    result.AddRange(GetChildDocuments(rootDoc.Id));
                }

                return options.HasFlag(DocumentsGettingOptions.ExcludeFolders) ? result.Where(x => !x.IsDirectory) : result;
            }
            else
            {
                return options.HasFlag(DocumentsGettingOptions.ExcludeFolders) ? parentDocuments.Where(doc => !doc.IsDirectory) : parentDocuments;
            }
        }

        private List<Document> GetChildDocuments(DocumentId parentId)
        {
            var result = new List<Document>();

            var children = documents.Where(x => x.ParentId == parentId);

            result.AddRange(children);

            foreach (var child in children)
            {
                result.AddRange(GetChildDocuments(child.Id));
            }

            return result;
        }

        private bool DoesTheUserHavePermissionToCreateDocumentInTheProjectResultFolder(IAuthenticatedUser user) => user.IsAdmin || IsUserAParticipant(user.Guid) || IsUserACurator(user.Guid);
        private bool DoesTheUserHavePermissionToCreateDocumentInTheIterationResultFolder(IAuthenticatedUser user) => DoesTheUserHavePermissionToCreateDocumentInTheProjectResultFolder(user);
        private bool DoesTheUserHavePermissionToCreateDocumentInARegularFolder(IAuthenticatedUser user) => user.IsAdmin || IsUserAParticipant(user.Guid) || IsUserACurator(user.Guid) || IsUserAnExpert(user.Guid);

        public ActionAvailabilityResult CanCreateProjectReport(IAuthenticatedUser user)
        {
            if (!DoesTheUserHavePermissionToCreateDocumentInTheProjectResultFolder(user))
            {
                return ActionAvailabilityResult.Unavailable(ERROR_FORBIDDEN);
            }

            if (Completed)
            {
                return ActionAvailabilityResult.Unavailable(ERROR_PROJECT_IS_COMPLETED);
            }

            if (HasProjectReport())
            {
                return ActionAvailabilityResult.Unavailable("Отчет по проекту уже загружен");
            }

            return ActionAvailabilityResult.Available();
        }

        public Result<Document> CreateProjectReport(IAuthenticatedUser user, UploadedFile uploadedFile, string title)
        {
            var availability = CanCreateProjectReport(user);

            if (availability)
            {
                var file = new Document(user.Guid, Id, title, null);

                file.MakeFile(uploadedFile.Name, uploadedFile.Content);
                file.MarkAsTheProjectReport();

                documents.Add(file);

                return Result.Success(file);
            }
            else
            {
                return Result<Document>.Failure(availability.Reasons);
            }
        }

        public ActionAvailabilityResult CanCreateProjectPresentation(IAuthenticatedUser user)
        {
            if (!DoesTheUserHavePermissionToCreateDocumentInTheProjectResultFolder(user))
            {
                return ActionAvailabilityResult.Unavailable(ERROR_FORBIDDEN);
            }

            if (Completed)
            {
                return ActionAvailabilityResult.Unavailable(ERROR_PROJECT_IS_COMPLETED);
            }

            if (HasProjectPresentation())
            {
                return ActionAvailabilityResult.Unavailable("Презентация проекта уже загружена");
            }

            return ActionAvailabilityResult.Available();
        }

        public Result<Document> CreateProjectPresentation(IAuthenticatedUser user, UploadedFile uploadedFile, string title)
        {
            var availability = CanCreateProjectPresentation(user);

            if (availability)
            {
                var file = new Document(user.Guid, Id, title, null);

                file.MakeFile(uploadedFile.Name, uploadedFile.Content);
                file.MarkAsTheProjectPresentation();

                documents.Add(file);

                return Result.Success(file);
            }
            else
            {
                return Result<Document>.Failure(availability.Reasons);
            }
        }

        public ActionAvailabilityResult CanCreateDocumentInTheRootFolder(IAuthenticatedUser user)
        {
            if (Completed)
            {
                return ActionAvailabilityResult.Unavailable(ERROR_PROJECT_IS_COMPLETED);
            }

            if (!DoesTheUserHavePermissionToCreateDocumentInARegularFolder(user))
            {
                return ActionAvailabilityResult.Unavailable(ERROR_FORBIDDEN);
            }

            return ActionAvailabilityResult.Available();
        }

        public ActionAvailabilityResult CanCreateDocumentInTheProjectResultFolder(IAuthenticatedUser user)
        {
            if (Completed)
            {
                return ActionAvailabilityResult.Unavailable(ERROR_PROJECT_IS_COMPLETED);
            }

            if (!DoesTheUserHavePermissionToCreateDocumentInTheProjectResultFolder(user))
            {
                return ActionAvailabilityResult.Unavailable(ERROR_FORBIDDEN);
            }

            return ActionAvailabilityResult.Available();
        }

        public ActionAvailabilityResult CanCreateDocumentInTheIterationResultFolder(IAuthenticatedUser user)
        {
            if (Completed)
            {
                return ActionAvailabilityResult.Unavailable(ERROR_PROJECT_IS_COMPLETED);
            }

            if (!DoesTheUserHavePermissionToCreateDocumentInTheIterationResultFolder(user))
            {
                return ActionAvailabilityResult.Unavailable(ERROR_FORBIDDEN);
            }

            return ActionAvailabilityResult.Available();
        }

        public ActionAvailabilityResult CanCreateDocumentInTheIterationAttachmentsFolder(IAuthenticatedUser user)
        {
            if (Completed)
            {
                return ActionAvailabilityResult.Unavailable(ERROR_PROJECT_IS_COMPLETED);
            }

            if (!DoesTheUserHavePermissionToCreateDocumentInARegularFolder(user))
            {
                return ActionAvailabilityResult.Unavailable(ERROR_FORBIDDEN);
            }

            return ActionAvailabilityResult.Available();
        }

        public ActionAvailabilityResult CanCreateDocumentInTheFolder(IAuthenticatedUser user, DocumentId folderId)
        {
            if (Completed)
            {
                return ActionAvailabilityResult.Unavailable(ERROR_PROJECT_IS_COMPLETED);
            }

            var folder = documents.SingleOrDefault(x => x.Id == folderId);

            if (folder is null)
            {
                return ActionAvailabilityResult.Unavailable("Папки с заданным идентификатором не существует");
            }

            if (!folder.IsDirectory)
            {
                return ActionAvailabilityResult.Unavailable("Документ с заданным идентификатором не является папкой");
            }

            var parentFolder = folder;

            while (parentFolder is not null)
            {
                if (parentFolder.IsProjectResult)
                {
                    return DoesTheUserHavePermissionToCreateDocumentInTheProjectResultFolder(user)
                        ? ActionAvailabilityResult.Available()
                        : ActionAvailabilityResult.Unavailable(ERROR_FORBIDDEN);
                }
                else if (parentFolder.IsIterationResult())
                {
                    return DoesTheUserHavePermissionToCreateDocumentInTheIterationResultFolder(user)
                        ? ActionAvailabilityResult.Available()
                        : ActionAvailabilityResult.Unavailable(ERROR_FORBIDDEN);
                }

                parentFolder = parentFolder.ParentId is not null ? documents.SingleOrDefault(doc => doc.Id == parentFolder.ParentId) : null;
            }

            return DoesTheUserHavePermissionToCreateDocumentInARegularFolder(user)
                ? ActionAvailabilityResult.Available()
                : ActionAvailabilityResult.Unavailable(ERROR_FORBIDDEN);
        }

        public Result<Document> CreateFolderInTheRootFolder(IAuthenticatedUser user, string title, string? description)
        {
            var availability = CanCreateDocumentInTheRootFolder(user);

            if (availability)
            {
                var folder = new Document(user.Guid, Id, title, description);

                folder.MakeDirectory();

                documents.Add(folder);

                return Result.Success(folder);
            }
            else
            {
                return Result<Document>.Failure(availability.Reasons);
            }
        }

        public Result<Document> CreateFolderInTheFolder(IAuthenticatedUser user, DocumentId parentFolderId, string title, string? description)
        {
            var availability = CanCreateDocumentInTheFolder(user, parentFolderId);

            if (availability)
            {
                var folder = new Document(user.Guid, Id, title, description);

                folder.MakeDirectory();
                folder.MoveToTheFolder(parentFolderId);

                documents.Add(folder);

                return Result.Success(folder);
            }
            else
            {
                return Result<Document>.Failure(availability.Reasons);
            }
        }

        public Result<Document> CreateFolderInTheProjectResultFolder(IAuthenticatedUser user, string title, string? description)
        {
            var availability = CanCreateDocumentInTheProjectResultFolder(user);

            if (availability)
            {
                var folder = new Document(user.Guid, Id, title, description);

                folder.MakeDirectory();
                folder.MoveToTheProjectResultsFolder();

                documents.Add(folder);

                return Result.Success(folder);
            }
            else
            {
                return Result<Document>.Failure(availability.Reasons);
            }
        }

        public Result<Document> CreateFolderInTheIterationResultFolder(IAuthenticatedUser user, IterationId iterationId, string title, string? description)
        {
            var availability = CanCreateDocumentInTheIterationResultFolder(user);

            if (availability)
            {
                var folder = new Document(user.Guid, Id, title, description);

                folder.MakeDirectory();
                folder.MoveToTheIterationResultsFolder(iterationId);

                documents.Add(folder);

                return Result.Success(folder);
            }
            else
            {
                return Result<Document>.Failure(availability.Reasons);
            }
        }

        public Result<Document> CreateFolderInTheIterationAttachFolder(IAuthenticatedUser user, IterationId iterationId, string title, string? description)
        {
            var availability = CanCreateDocumentInTheIterationAttachmentsFolder(user);

            if (availability)
            {
                var folder = new Document(user.Guid, Id, title, description);

                folder.MakeDirectory();
                folder.MoveToTheIterationAttachmentsFolder(iterationId);

                documents.Add(folder);

                return Result.Success(folder);
            }
            else
            {
                return Result<Document>.Failure(availability.Reasons);
            }
        }

        public Result<Document> CreateLinkInTheRootFolder(IAuthenticatedUser user, string url, string title, string? description)
        {
            var availability = CanCreateDocumentInTheRootFolder(user);

            if (availability)
            {
                var link = new Document(user.Guid, Id, title, description);

                link.MakeLink(url);

                documents.Add(link);

                return Result.Success(link);
            }
            else
            {
                return Result<Document>.Failure(availability.Reasons);
            }
        }

        public Result<Document> CreateLinkInTheFolder(IAuthenticatedUser user, DocumentId parentFolderId, string url, string title, string? description)
        {
            var availability = CanCreateDocumentInTheFolder(user, parentFolderId);

            if (availability)
            {
                var link = new Document(user.Guid, Id, title, description);

                link.MakeLink(url);
                link.MoveToTheFolder(parentFolderId);

                documents.Add(link);

                return Result.Success(link);
            }
            else
            {
                return Result<Document>.Failure(availability.Reasons);
            }
        }

        public Result<Document> CreateLinkInTheProjectResultFolder(IAuthenticatedUser user, string url, string title, string? description)
        {
            var availability = CanCreateDocumentInTheProjectResultFolder(user);

            if (availability)
            {
                var link = new Document(user.Guid, Id, title, description);

                link.MakeLink(url);
                link.MoveToTheProjectResultsFolder();

                documents.Add(link);

                return Result.Success(link);
            }
            else
            {
                return Result<Document>.Failure(availability.Reasons);
            }
        }

        public Result<Document> CreateLinkInTheIterationResultFolder(IAuthenticatedUser user, IterationId iterationId, string url, string title, string? description)
        {
            var availability = CanCreateDocumentInTheIterationResultFolder(user);

            if (availability)
            {
                var link = new Document(user.Guid, Id, title, description);

                link.MakeLink(url);
                link.MoveToTheIterationResultsFolder(iterationId);

                documents.Add(link);

                return Result.Success(link);
            }
            else
            {
                return Result<Document>.Failure(availability.Reasons);
            }
        }

        public Result<Document> CreateLinkInTheIterationAttachFolder(IAuthenticatedUser user, IterationId iterationId, string url, string title, string? description)
        {
            var availability = CanCreateDocumentInTheIterationAttachmentsFolder(user);

            if (availability)
            {
                var link = new Document(user.Guid, Id, title, description);

                link.MakeLink(url);
                link.MoveToTheIterationAttachmentsFolder(iterationId);

                documents.Add(link);

                return Result.Success(link);
            }
            else
            {
                return Result<Document>.Failure(availability.Reasons);
            }
        }

        public Result<Document> CreateFileInTheRootFolder(IAuthenticatedUser user, UploadedFile uploadedFile, string title, string? description)
        {
            var availability = CanCreateDocumentInTheRootFolder(user);

            if (availability)
            {
                var file = new Document(user.Guid, Id, title, description);

                file.MakeFile(uploadedFile.Name, uploadedFile.Content);

                documents.Add(file);

                return Result.Success(file);
            }
            else
            {
                return Result<Document>.Failure(availability.Reasons);
            }
        }

        public Result<Document> CreateFileInTheFolder(IAuthenticatedUser user, DocumentId parentFolderId, UploadedFile uploadedFile, string title, string? description)
        {
            var availability = CanCreateDocumentInTheFolder(user, parentFolderId);

            if (availability)
            {
                var file = new Document(user.Guid, Id, title, description);

                file.MakeFile(uploadedFile.Name, uploadedFile.Content);
                file.MoveToTheFolder(parentFolderId);

                documents.Add(file);

                return Result.Success(file);
            }
            else
            {
                return Result<Document>.Failure(availability.Reasons);
            }
        }

        public Result<Document> CreateFileInTheProjectResultFolder(IAuthenticatedUser user, UploadedFile uploadedFile, string title, string? description)
        {
            var availability = CanCreateDocumentInTheProjectResultFolder(user);

            if (availability)
            {
                var file = new Document(user.Guid, Id, title, description);

                file.MakeFile(uploadedFile.Name, uploadedFile.Content);
                file.MoveToTheProjectResultsFolder();

                documents.Add(file);

                return Result.Success(file);
            }
            else
            {
                return Result<Document>.Failure(availability.Reasons);
            }
        }

        public Result<Document> CreateFileInTheIterationResultFolder(IAuthenticatedUser user, IterationId iterationId, UploadedFile uploadedFile, string title, string? description)
        {
            var availability = CanCreateDocumentInTheIterationResultFolder(user);

            if (availability)
            {
                var file = new Document(user.Guid, Id, title, description);

                file.MakeFile(uploadedFile.Name, uploadedFile.Content);
                file.MoveToTheIterationResultsFolder(iterationId);

                documents.Add(file);

                return Result.Success(file);
            }
            else
            {
                return Result<Document>.Failure(availability.Reasons);
            }
        }

        public Result<Document> CreateFileInTheIterationAttachFolder(IAuthenticatedUser user, IterationId iterationId, UploadedFile uploadedFile, string title, string? description)
        {
            var availability = CanCreateDocumentInTheIterationAttachmentsFolder(user);

            if (availability)
            {
                var file = new Document(user.Guid, Id, title, description);

                file.MakeFile(uploadedFile.Name, uploadedFile.Content);
                file.MoveToTheIterationAttachmentsFolder(iterationId);

                documents.Add(file);

                return Result.Success(file);
            }
            else
            {
                return Result<Document>.Failure(availability.Reasons);
            }
        }

        public ActionAvailabilityResult CanChangeDocument(IAuthenticatedUser user, Document document)
        {
            if (Completed)
            {
                return ActionAvailabilityResult.Unavailable(ERROR_PROJECT_IS_COMPLETED);
            }

            if (document.IsProjectResult)
            {
                // TODO: добавить проверку на то, не является ли этот документ картинкой для сайта-визитки

                if (Publication is not null)
                {
                    if (document.CreatedAt <= Publication.PublishedAt)
                    {
                        return ActionAvailabilityResult.Unavailable("Нельзя изменять опубликованные результаты проекта");
                    }
                }
            }
            else
            {
                var documentIterationId = document.GetIterationId();

                if (documentIterationId is not null)
                {
                    if (document.IsIterationResult(documentIterationId))
                    {
                        var iteration = Iterations.SingleOrDefault(x => x.Id == documentIterationId);

                        if (iteration is not null && iteration.PublishedAt.HasValue)
                        {
                            if (document.CreatedAt <= iteration.PublishedAt.Value)
                            {
                                return ActionAvailabilityResult.Unavailable("Нельзя изменять опубликованные результаты итерации");
                            }
                        }
                    }
                }
            }

            var parentDoc = document;

            while (parentDoc is not null)
            {
                if (parentDoc.IsProjectResult)
                {
                    if (Publication is not null)
                    {
                        if (document.CreatedAt <= Publication.PublishedAt)
                        {
                            return ActionAvailabilityResult.Unavailable("Нельзя изменять опубликованные результаты проекта");
                        }
                    }
                }
                else if (parentDoc.IsIterationResult())
                {
                    var iterationId = parentDoc.GetIterationId();
                    var iteration = iterations.SingleOrDefault(x => x.Id == iterationId);

                    if (iteration is not null && iteration.PublishedAt.HasValue)
                    {
                        if (document.CreatedAt <= iteration.PublishedAt.Value)
                        {
                            return ActionAvailabilityResult.Unavailable("Нельзя изменять опубликованные результаты итерации");
                        }
                    }
                }

                parentDoc = parentDoc.ParentId is not null ? documents.SingleOrDefault(doc => doc.Id == parentDoc.ParentId) : null;
            }

            if (user.IsAdmin || IsUserACurator(user.Guid) || IsUserTheTeamLeader(user.Guid) || IsUserTheAdministrator(user.Guid))
            {
                return ActionAvailabilityResult.Available();
            }

            if ((IsUserAParticipant(user.Guid) || IsUserAnExpert(user.Guid)) && (document.CreatorId == user.Guid))
            {
                return ActionAvailabilityResult.Available();
            }

            return ActionAvailabilityResult.Unavailable(ERROR_FORBIDDEN);
        }

        public ActionAvailabilityResult CanDeleteDocument(IAuthenticatedUser user, Document document)
        {
            if (Completed)
            {
                return ActionAvailabilityResult.Unavailable(ERROR_PROJECT_IS_COMPLETED);
            }

            if (document.IsProjectResult)
            {
                // TODO: добавить проверку на то, не является ли этот документ картинкой для сайта-визитки

                if (Publication is not null)
                {
                    if (document.CreatedAt <= Publication.PublishedAt)
                    {
                        return ActionAvailabilityResult.Unavailable("Нельзя удалять опубликованные результаты проекта");
                    }
                }
            }
            else
            {
                var documentIterationId = document.GetIterationId();

                if (documentIterationId is not null)
                {
                    if (document.IsIterationResult(documentIterationId))
                    {
                        var iteration = Iterations.SingleOrDefault(x => x.Id == documentIterationId);

                        if (iteration is not null && iteration.PublishedAt.HasValue)
                        {
                            if (document.CreatedAt <= iteration.PublishedAt.Value)
                            {
                                return ActionAvailabilityResult.Unavailable("Нельзя удалять опубликованные результаты итерации");
                            }
                        }
                    }
                }
            }

            var parentDoc = document;

            while (parentDoc is not null)
            {
                if (parentDoc.IsProjectResult)
                {
                    if (Publication is not null)
                    {
                        if (document.CreatedAt <= Publication.PublishedAt)
                        {
                            return ActionAvailabilityResult.Unavailable("Нельзя удалять опубликованные результаты проекта");
                        }
                    }
                }
                else if (parentDoc.IsIterationResult())
                {
                    var iterationId = parentDoc.GetIterationId();
                    var iteration = iterations.SingleOrDefault(x => x.Id == iterationId);

                    if (iteration is not null && iteration.PublishedAt.HasValue)
                    {
                        if (document.CreatedAt <= iteration.PublishedAt.Value)
                        {
                            return ActionAvailabilityResult.Unavailable("Нельзя удалять опубликованные результаты итерации");
                        }
                    }
                }

                parentDoc = parentDoc.ParentId is not null ? documents.SingleOrDefault(doc => doc.Id == parentDoc.ParentId) : null;
            }

            if (user.IsAdmin || IsUserACurator(user.Guid) || IsUserTheTeamLeader(user.Guid) || IsUserTheAdministrator(user.Guid))
            {
                return ActionAvailabilityResult.Available();
            }

            if ((IsUserAParticipant(user.Guid) || IsUserAnExpert(user.Guid)) && (document.CreatorId == user.Guid))
            {
                return ActionAvailabilityResult.Available();
            }

            return ActionAvailabilityResult.Unavailable(ERROR_FORBIDDEN);
        }

        private void DeleteDocumentInternal(DocumentId documentId)
        {
            var doc = documents.SingleOrDefault(doc => doc.Id == documentId);

            if (doc is not null)
            {
                documents.Remove(doc);
            }
        }

        public void DeleteDocument(UserGuid initiatorId, DocumentId documentId)
        {
            // TODO: проверять возможность удаления, возвращать Result
            DeleteDocumentInternal(documentId);
        }
    }
}
