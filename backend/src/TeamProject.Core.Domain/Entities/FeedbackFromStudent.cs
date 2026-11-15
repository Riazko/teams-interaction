using TeamProject.Core.Domain.Contracts;
using TeamProject.Core.Domain.Services;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Users.Contract.Models;

namespace TeamProject.Core.Domain.Entities
{
    public class FeedbackFromStudent : IHasUserDetails
    {
        private FeedbackFromStudent()
        {
            // EF
        }

        public FeedbackFromStudent(InstanceId instanceId, UserGuid creatorId)
        {
            InstanceId = instanceId;
            CreatorId = creatorId;
            CreatedAt = DateTime.UtcNow;
        }

        public InstanceId InstanceId { get; private set; } = null!;

        public UserGuid CreatorId { get; private set; } = null!;

        public DateTime CreatedAt { get; private set; }

        public DateTime? UpdatedAt { get; set; }

        public int CustomerScore { get; set; }

        public int EmploymentScore { get; set; }

        public string? EmploymentComment { get; set; }

        public int ProfessionalDevelopmentScore { get; set; }

        public string? ProfessionalDevelopmentComment { get; set; }

        public int CuratorScore { get; set; }

        public string? CuratorComment { get; set; }

        public int ProcessScore { get; set; }

        public string? ProcessComment { get; set; }

        public string? Feedback { get; set; }

        private IUserDetailsAccessor? userDetailsAccessor;

        public void InjectService(IUserDetailsAccessor userDetailsAccessor) => this.userDetailsAccessor = userDetailsAccessor;

        /// <summary>
        /// Получить сведения об авторе отзыва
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
