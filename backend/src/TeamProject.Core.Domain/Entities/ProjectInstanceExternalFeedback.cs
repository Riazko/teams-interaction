using TeamProject.Core.Domain.Contracts;
using TeamProject.Core.Domain.Services;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Users.Contract.Models;

namespace TeamProject.Core.Domain.Entities
{
    public class ProjectInstanceExternalFeedback : IHasUserDetails
    {
        /// <summary>
        /// ID экземпляра проекта
        /// </summary>
        public InstanceId InstanceId { get; set; } = null!;

        /// <summary>
        /// Роль (заказчик/эксперт)
        /// </summary>
        public string Role { get; set; } = null!;

        /// <summary>
        /// ID персоны (из lk-user)
        /// </summary>
        public Guid PersonId { get; set; }

        /// <summary>
        /// ФИО персоны
        /// </summary>
        public string PersonName { get; set; } = null!;

        /// <summary>
        /// Должность
        /// </summary>
        public string? JobPosition { get; set; }

        /// <summary>
        /// ссылка на логотип партнера
        /// </summary>
        public string? OrganizationLogoUrl { get; set; }

        /// <summary>
        /// отзыв по работе с командой
        /// </summary>
        public string? Feedback { get; set; }

        public DateTime UpdatedAt { get; set; }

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

            return await userDetailsAccessor.GetAsync(new UserGuid(PersonId), cancellationToken);
        }
    }
}
