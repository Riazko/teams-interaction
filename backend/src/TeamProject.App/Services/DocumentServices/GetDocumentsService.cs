using Ardalis.Result;
using TeamProject.App.DTO.Outgoing.Document;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Core.Domain.Entities;
using TeamProject.Core.Domain.Models;
using TeamProject.Domain.ValueObjects.Document;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Domain.ValueObjects.ProjectInstance;

namespace TeamProject.App.Services.DocumentServices
{
    public class GetDocumentsService(ICoreDbContext dbContext)
    {
        public async Task<Result<RootFolderDTO>> GetRootFolderDocumentsAsync(IAuthenticatedUser user, InstanceId instanceId, CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(instanceId, cancellationToken);

            if (projectInstance is null)
            {
                return Result.NotFound();
            }

            if (!projectInstance.HasPermissionToView(user))
            {
                return Result.Forbidden();
            }

            var documents = projectInstance.GetDocumentsFromTheRootFolder();

            return new RootFolderDTO(await GetFolderContentAsync(projectInstance, documents, user, null, cancellationToken))
            {
                CanCreate = projectInstance.CanCreateDocumentInTheRootFolder(user),
            };
        }

        public async Task<Result<CustomDirectoryFolderDTO>> GetFolderDocumentsAsync(IAuthenticatedUser user, DocumentId directoryId, CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByDocumentIdAsync(directoryId, cancellationToken);

            if (projectInstance is null)
            {
                return Result.NotFound();
            }

            var directory = projectInstance.Documents.Single(x => x.Id == directoryId);

            if (!directory.IsDirectory)
            {
                return Result.NotFound();
            }

            if (!projectInstance.HasPermissionToView(user))
            {
                return Result.Forbidden();
            }

            var documents = projectInstance.GetDocumentsFromTheFolder(directoryId);

            return new CustomDirectoryFolderDTO(await GetFolderContentAsync(projectInstance, documents, user, null, cancellationToken))
            {
                Directory = new ParentDirectoryDTO(directory.Id, directory.Title, directory.ParentId),
                CanCreate = projectInstance.CanCreateDocumentInTheFolder(user, directoryId),
            };
        }

        public async Task<Result<ProjectResultsFolderDTO>> GetProjectResultDocumentsAsync(IAuthenticatedUser user, InstanceId instanceId, CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(instanceId, cancellationToken);

            if (projectInstance is null)
            {
                return Result.NotFound();
            }

            if (!projectInstance.HasPermissionToView(user))
            {
                return Result.Forbidden();
            }

            var documents = projectInstance.GetDocumentsFromTheProjectResultFolder();

            var docReport = projectInstance.HasProjectReport() ? projectInstance.GetProjectReport() : null;

            var docPresentation = projectInstance.HasProjectPresentation() ? projectInstance.GetProjectPresentation() : null;

            var hasRequiredDocuments = docReport is not null && docPresentation is not null;

            var published = await GetPublishedDTO(projectInstance, cancellationToken);

            var dto = new ProjectResultsFolderDTO(await GetFolderContentAsync(projectInstance, documents, user, projectInstance.Publication?.PublishedAt, cancellationToken))
            {
                CanCreate = projectInstance.CanCreateDocumentInTheProjectResultFolder(user),
                CanPublish = !projectInstance.Completed && projectInstance.HasPermissionToPublishProjectResultDocuments(user) && hasRequiredDocuments,
                Published = published,
            };

            if (docReport is not null)
            {
                dto.SetReportId(docReport.Id);
            }

            if (docPresentation is not null)
            {
                dto.SetPresentationId(docPresentation.Id);
            }

            return dto;
        }

        public async Task<Result<IterationFolderDTO>> GetIterationResultDocumentsAsync(IAuthenticatedUser user, IterationId iterationId, CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByIterationIdAsync(iterationId, cancellationToken);

            if (projectInstance is null)
            {
                return Result.NotFound();
            }

            if (!projectInstance.HasPermissionToView(user))
            {
                return Result.Forbidden();
            }

            var iteration = projectInstance.Iterations.Single(x => x.Id == iterationId);
            var documents = projectInstance.GetDocumentsFromTheIterationResultFolder(iteration.Id);

            var published = await GetPublishedDTO(iteration, cancellationToken);

            return new IterationFolderDTO(await GetFolderContentAsync(projectInstance, documents, user, iteration.PublishedAt, cancellationToken))
            {
                CanCreate = projectInstance.CanCreateDocumentInTheIterationResultFolder(user),
                CanPublish = projectInstance.CanPublishIterationResults(user, iteration),
                CanUnPublish = user.Permissions.HasFlag(Domain.ValueObjects.User.UserPermissions.Admin),
                IsPublished = iteration.PublishedAt.HasValue,
                Published = published,
            };
        }

        public async Task<Result<IterationFolderDTO>> GetIterationAttachmentDocumentsAsync(IAuthenticatedUser user, IterationId iterationId, CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByIterationIdAsync(iterationId, cancellationToken);

            if (projectInstance is null)
            {
                return Result.NotFound();
            }

            if (!projectInstance.HasPermissionToView(user))
            {
                return Result.Forbidden();
            }

            var iteration = projectInstance.Iterations.Single(x => x.Id == iterationId);
            var documents = projectInstance.GetDocumentsFromTheIterationAttachFolder(iteration.Id);

            return new IterationFolderDTO(await GetFolderContentAsync(projectInstance, documents, user, null, cancellationToken))
            {
                CanCreate = projectInstance.CanCreateDocumentInTheIterationAttachmentsFolder(user),
                CanPublish = false, // TODO: возвращать другой класс, так как эта папка не публикуется в принципе
            };
        }

        private static async Task<FolderContentDTO> GetFolderContentAsync(
            ProjectInstance projectInstance,
            IEnumerable<Document> documents,
            IAuthenticatedUser user,
            DateTime? publishedAt,
            CancellationToken cancellationToken)
        {
            var docsTasks = documents
                .Where(x => !x.IsDirectory)
                .Select(async doc =>
                {
                    var author = await doc.GetCreatorAsync(cancellationToken);

                    var isUserTheCreator = doc.CreatorId == user.Guid;

                    var isNotPublished = !publishedAt.HasValue || (publishedAt.Value < doc.CreatedAt);

                    var dto = new ChildDocumentDTO()
                    {
                        Id = doc.Id,
                        CreatedAt = doc.CreatedAt,
                        Author = author.FullName,
                        Title = doc.Title,
                        Description = doc.Description,
                        Filename = doc.Filename,
                        Link = doc.Link,
                        CanChange = projectInstance.CanChangeDocument(user, doc),
                        CanDelete = projectInstance.CanDeleteDocument(user, doc),
                    };

                    return dto;
                });

            var dirsTasks = documents
                .Where(doc => doc.IsDirectory)
                .Select(async doc =>
                {
                    var author = await doc.GetCreatorAsync(cancellationToken);

                    var isUserTheCreator = doc.CreatorId == user.Guid;

                    var isNotPublished = !publishedAt.HasValue || (publishedAt.Value < doc.CreatedAt);

                    var dto = new ChildDirectoryDTO(doc.Id, doc.Title)
                    {
                        CreatedAt = doc.CreatedAt,
                        Author = author.FullName,
                        CanChange = projectInstance.CanChangeDocument(user, doc),
                        CanDelete = projectInstance.CanDeleteDocument(user, doc),
                    };
                    return dto;
                });

            var docs = await Task.WhenAll(docsTasks);
            var dirs = await Task.WhenAll(dirsTasks);

            return new FolderContentDTO(dirs.OrderBy(x => x.Title), docs.OrderBy(x => x.Title));
        }

        private static async Task<PublishedDTO?> GetPublishedDTO(ProjectInstance instance, CancellationToken cancellationToken)
        {
            if (instance.Publication is not null)
            {
                var publisher = await instance.Publication.GetCreatorAsync(cancellationToken);

                return new PublishedDTO()
                {
                    PublishedAt = instance.Publication.PublishedAt,
                    PublisherName = publisher.FullName,
                    PublisherRole = instance.Publication.Role,
                    Comment = instance.Publication.Comment,
                };
                
            }
            return null;
        }

        private static async Task<PublishedDTO?> GetPublishedDTO(Iteration iteration, CancellationToken cancellationToken)
        {
            if (iteration.PublisherId is not null && iteration.PublishedAt.HasValue)
            {
                var publisher = await iteration.GetPublisherAsync(cancellationToken);

                return new PublishedDTO()
                {
                    PublishedAt = iteration.PublishedAt.Value,
                    PublisherName = publisher.FullName,
                    PublisherRole = iteration.PublishedByRole,
                    Comment = iteration.PublishedComment,
                };
            }
            return null;
        }
    }
}
