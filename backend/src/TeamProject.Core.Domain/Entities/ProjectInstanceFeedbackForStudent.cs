using TeamProject.Core.Domain.Contracts;
using TeamProject.Core.Domain.Services;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Student;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Users.Contract.Models;

namespace TeamProject.Core.Domain.Entities
{
    public class ProjectInstanceFeedbackForStudent : IHasUserDetails
    {
        private ProjectInstanceFeedbackForStudent()
        {
            // EF
        }

        public ProjectInstanceFeedbackForStudent(InstanceId instanceId, UserGuid creatorId, StudentId studentId)
        {
            Id = Guid.NewGuid();
            CreatedAt = DateTime.UtcNow;
            InstanceId = instanceId;
            CreatorId = creatorId;
            StudentId = studentId;
        }

        public Guid Id { get; private set; }

        public DateTime CreatedAt { get; private set; }

        public InstanceId InstanceId { get; private set; } = null!;

        public UserGuid CreatorId { get; private set; } = null!;

        public StudentId StudentId { get; private set; } = null!;

        public UserRoleInProject AuthorRoleId { get; set; }

        public string? Feedback { get; set; }

        public int? Stars { get; set; }

        public EmploymentPotential EmploymentPotential { get; set; }

        private IUserDetailsAccessor? userDetailsAccessor;

        public void InjectService(IUserDetailsAccessor userDetailsAccessor) => this.userDetailsAccessor = userDetailsAccessor;

        /// <summary>
        /// Получить сведения об авторе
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
