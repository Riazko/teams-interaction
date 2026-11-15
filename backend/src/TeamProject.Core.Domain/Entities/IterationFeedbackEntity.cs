using TeamProject.Domain.ValueObjects.Iteration;

namespace TeamProject.Core.Domain.Entities
{
    /// <summary>
    /// Комментарий к итерации от заказчика проекта
    /// </summary>
    public class IterationFeedbackEntity
    {
        private IterationFeedbackEntity()
        {
            // EF
        }

        public IterationFeedbackEntity(IterationId iterationId, string comment, string authorName, string authorRole)
        {
            CreatedAt = DateTime.UtcNow;

            IterationId = iterationId;
            Comment = comment;
            AuthorName = authorName;
            AuthorRole = authorRole;
        }

        public int Id { get; private set; }

        public IterationId IterationId { get; private set; } = null!;

        public DateTime CreatedAt { get; private set; }

        public string Comment { get; private set; } = null!;

        public string AuthorName { get; set; } = null!;

        public string AuthorRole { get; set; } = null!;
    }
}
