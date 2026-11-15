using TeamProject.Core.Domain.Services;

namespace TeamProject.Core.Domain.Contracts
{
    public interface IHasUserDetails
    {
        /// <summary>
        /// Внедрить в сущность сервис работы с данными пользователей
        /// </summary>
        void InjectService(IUserDetailsAccessor userDetailsAccessor);
    }
}
