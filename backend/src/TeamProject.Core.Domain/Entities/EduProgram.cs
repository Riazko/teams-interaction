using TeamProject.Core.Domain.Contracts;
using TeamProject.Core.Domain.Services;
using TeamProject.Domain.ValueObjects.EduProgram;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Users.Contract.Models;

namespace TeamProject.Core.Domain.Entities
{
    /// <summary>
    /// Образовательная программа
    /// </summary>
    public class EduProgram : IHasUserDetails
    {
        private EduProgram()
        {
            // EF
        }

        /// <summary>
        /// Образовательная программа
        /// </summary>
        /// <param name="id">Идентификатор УПОП</param>
        /// <param name="code">Код программы</param>
        /// <param name="title">Название</param>
        /// <param name="uuid">Идентификатор UNI</param>
        public EduProgram(ProgramId id, string title, ProgramCode code, ProgramUuid uuid)
        {
            Id = id;
            Title = title;
            Code = code;
            UUID = uuid;
            AssistantIds = [];
        }

        public ProgramId Id { get; private set; } = null!;

        public string Title { get; private set; } = null!;

        public ProgramCode Code { get; private set; } = null!;

        public ProgramUuid UUID { get; private set; } = null!;

        public UserGuid? ManagerId { get; private set; }

        public UserGuid[] AssistantIds { get; private set; } = null!;

        /// <summary>
        /// Проекты этой ОП имеют возможность пользоваться GitLab. Признак не редактируемый, выставляется вручную в БД
        /// </summary>
        public bool HasAccessToGitLab { get; private set; }

        /// <summary>
        /// Обновить данные
        /// </summary>
        public void Update(string title, ProgramCode code, ProgramUuid uuid)
        {
            Title = title;
            Code = code;
            UUID = uuid;
        }

        /// <summary>
        /// Назначить пользователя РОПом
        /// </summary>
        public void SetManagerId(UserGuid? userGuid)
        {
            ManagerId = userGuid;
        }

        /// <summary>
        /// Назначить пользователей заместителями РОПа
        /// </summary>
        public void SetAssistantIds(IEnumerable<UserGuid> userGuids)
        {
            AssistantIds = [.. userGuids];
        }

        private IUserDetailsAccessor? userDetailsAccessor;

        public void InjectService(IUserDetailsAccessor userDetailsAccessor) => this.userDetailsAccessor = userDetailsAccessor;

        /// <summary>
        /// Получить сведения о РОП
        /// </summary>
        public async Task<PersonDetails> GetProgramManagerAsync(CancellationToken cancellationToken = default)
        {
            if (userDetailsAccessor is null)
            {
                throw new InvalidOperationException("Модуль \"Пользователи\" не инициализирован");
            }

            if (ManagerId is not null)
            {
                return await userDetailsAccessor.GetAsync(ManagerId, cancellationToken);
            }
            else
            {
                throw new InvalidOperationException("Идентификатор пользователя не указан");
            }
        }

        /// <summary>
        /// Получить сведения о участниках
        /// </summary>
        public async Task<IEnumerable<PersonDetails>> GetProgramManagerAssistantsAsync(CancellationToken cancellationToken = default)
        {
            if (userDetailsAccessor is null)
            {
                throw new InvalidOperationException("Модуль \"Пользователи\" не инициализирован");
            }

            var tasks = AssistantIds.Select(async assistantId => await userDetailsAccessor.GetAsync(assistantId, cancellationToken));

            return await Task.WhenAll(tasks);
        }
    }
}
