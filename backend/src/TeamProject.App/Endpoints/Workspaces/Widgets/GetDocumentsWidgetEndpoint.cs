using Microsoft.AspNetCore.Mvc;
using TeamProject.App.Repositories;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Document;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.Workspaces.Widgets
{
    internal class GetDocumentsWidgetEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/workspaces/{instanceId}/widgets/documents", HandleAsync)
                .RequireAuthorization()
                .WithTags("workspaces")
                .WithSummary("Получение данных для виджета \"Документы\"")
                .Produces(StatusCodes.Status200OK, typeof(GetDocumentsWidgetResponse));
        }

        private record GetDocumentsWidgetResponse(IEnumerable<GetDocumentsWidgetResponseItem> Iterations);

        public record GetDocumentsWidgetResponseItem
        {
            /// <summary>
            /// Общее количество документов
            /// </summary>
            public int Total { get; init; }

            /// <summary>
            /// Количество опубликованных документов
            /// </summary>
            public int Published { get; init; }
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] InstanceId instanceId,
            ITaskAttachmentRepository taskAttachmentRepository,
            ICoreDbContext dbContext,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(instanceId, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            if (!projectInstance.HasPermissionToView(user))
            {
                return Results.Forbid();
            }

            var documents = projectInstance.Documents;

            var dtoIterations = new List<GetDocumentsWidgetResponseItem>();

            foreach (var iteration in projectInstance.Iterations)
            {
                var iterationDocuments = new List<IterationDocument>();

                var iterationResults = documents.Where(x => x.IsIterationResult(iteration.Id));

                iterationDocuments.AddRange(GetIterationChildDocumentsRecursive(documents, iteration.Id, iterationResults));

                var iterationAttachs = documents.Where(x => x.IsIterationApplication(iteration.Id));

                iterationDocuments.AddRange(GetIterationChildDocumentsRecursive(documents, iteration.Id, iterationAttachs));

                var taskAttachments = await taskAttachmentRepository.GetByIterationIdAsync(iteration.Id, cancellationToken);

                var totalDocs = iterationDocuments.Count + taskAttachments.Count();
                var publishedDocs = 0;

                if (iteration.PublishedAt.HasValue)
                {
                    publishedDocs = iterationDocuments
                        .Where(doc => doc.CreatedAt <= iteration.PublishedAt.Value)
                        .Count();
                }

                var dtoIteration = new GetDocumentsWidgetResponseItem()
                {
                    Total = totalDocs,
                    Published = publishedDocs,
                };

                dtoIterations.Add(dtoIteration);
            }

            return Results.Ok(new GetDocumentsWidgetResponse(dtoIterations));
        }

        private static List<IterationDocument> GetIterationChildDocumentsRecursive(IEnumerable<Document> documents, IterationId iterationId, IEnumerable<Document> parents)
        {
            var result = new List<IterationDocument>();

            foreach (var document in parents)
            {
                if (!document.IsDirectory)
                {
                    result.Add(new IterationDocument(document.Id, iterationId, document.CreatedAt));
                }
                else
                {
                    var children = GetIterationChildDocumentsRecursive(documents, iterationId, documents.Where(x => x.ParentId == document.Id));

                    result.AddRange(children);
                }
            }

            return result;
        }

        /// <summary>
        /// Вспомогательный класс для подсчета количества документов, принадлежащих к итерациям
        /// </summary>
        private record IterationDocument(DocumentId Id, IterationId IterationId, DateTime CreatedAt);
    }
}
