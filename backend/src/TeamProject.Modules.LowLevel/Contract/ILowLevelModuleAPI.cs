using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.Modules.LowLevel.Contract
{
    public interface ILowLevelModuleAPI
    {
        /// <summary>
        /// Является ли пользователь "внешним" куратором
        /// </summary>
        public Task<bool> IsUserAnExternalCurator(UserGuid userId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Является ли пользователь "внутренним" куратором
        /// </summary>
        public Task<bool> IsUserAnInternalCurator(UserGuid userId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Является ли пользователь студентом
        /// </summary>
        public Task<bool> IsUserAStudent(UserGuid userId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Является ли пользователь экспертом
        /// </summary>
        public Task<bool> IsUserAnExpert(UserGuid userId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Является ли пользователь РОПом / заместителем РОПа
        /// </summary>
        public Task<bool> IsUserAProgramHead(UserGuid userId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Является ли пользователь заказчиком
        /// </summary>
        public Task<bool> IsUserACustomer(UserGuid userId, CancellationToken cancellationToken = default);

        public Task<IDictionary<InstanceId, CurrentIterationDTO>> GetCurrentIterationsAsync(IEnumerable<InstanceId> instanceIds, CancellationToken cancellationToken = default);
    }
}
