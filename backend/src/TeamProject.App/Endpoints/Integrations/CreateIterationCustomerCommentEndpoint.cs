using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.Integrations
{
    public class CreateIterationCustomerCommentEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPost("/api/v2/integrations/iterations/{iterationId}/comments", HandleAsync)
                .AllowAnonymous()
                .WithTags("integrations")
                .Produces(StatusCodes.Status200OK);
        }

        private class CreateIterationCustomerCommentRequest
        {
            [JsonPropertyName("text")]
            public string? Comment { get; set; }

            [JsonPropertyName("created_by")]
            public string? AuthorName { get; set; }

            [JsonPropertyName("created_by_role")]
            public string? AuthorRole { get; set; }
        }

        private class CreateIterationCustomerCommentResponse(int id, DateTime createdAt, string comment, string authorName, string authorRole)
        {
            [JsonPropertyName("id")]
            public int Id { get; } = id;

            [JsonPropertyName("date")]
            public DateTime CreatedAt { get; } = createdAt;

            [JsonPropertyName("text")]
            public string Comment { get; } = comment;

            [JsonPropertyName("author")]
            public string AuthorName { get; } = authorName;

            [JsonPropertyName("role")]
            public string AuthorRole { get; } = authorRole;
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] IterationId iterationId,
            [FromBody] CreateIterationCustomerCommentRequest requestDTO,
            TeamProjectDbContext dbContext,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(requestDTO.Comment))
            {
                return Results.BadRequest("Comment must be non-empty string");
            }

            if (string.IsNullOrEmpty(requestDTO.AuthorName))
            {
                return Results.BadRequest("Author name must be non-empty string");
            }

            if (string.IsNullOrEmpty(requestDTO.AuthorRole))
            {
                return Results.BadRequest("Author role must be non-empty string");
            }

            var feedback = new IterationFeedbackEntity(iterationId, requestDTO.Comment, requestDTO.AuthorName, requestDTO.AuthorRole);

            dbContext.IterationFeedbacks.Add(feedback);

            await dbContext.SaveChangesAsync(cancellationToken);

            return Results.Ok(new CreateIterationCustomerCommentResponse(feedback.Id, feedback.CreatedAt, feedback.Comment, feedback.AuthorName, feedback.AuthorRole));
        }
    }
}
