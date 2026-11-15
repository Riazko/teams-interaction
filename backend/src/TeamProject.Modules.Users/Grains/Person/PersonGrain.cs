using Microsoft.Extensions.Logging;
using TeamProject.Domain.ValueObjects.GitLab;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Users.Contract.Events;
using TeamProject.Modules.Users.Contract.Models;
using TeamProject.Modules.Users.Grains.UserExternalSource;
using TeamProject.Modules.Users.Storage;
using TeamProject.Modules.Users.Utils;
using TeamProject.Platform.FileStorage;
using TeamProject.Shared.EventBus;

namespace TeamProject.Modules.Users.Grains.Person
{
    //[ImplicitStreamSubscription(nameof(PersonProfileFetched))]
    //[ImplicitStreamSubscription(nameof(GitLabAccountCreated))]
    internal class PersonGrain(
        [PersistentState(nameof(PersonState), UsersGrainStorage.NAME)] IPersistentState<PersonState> grainState,
        //[FromKeyedServices(StreamProviderName.DEFAULT)] IStreamProvider streamProvider,
        IFileStorage fileStorage,
        IEventBus eventBus,
        ILogger<PersonGrain> logger) : Grain, IPersonGrain //, IStreamSubscriptionObserver, IAsyncObserver<PersonProfileFetched>, IAsyncObserver<GitLabAccountCreated>
    {
        #region Настройки

        /// <summary>
        /// Включено автоматическое обновление давно не обновлявшихся ФИО пользователей
        /// </summary>
        public const bool IS_NAME_AUTOUPDATE_ENABLED = false;

        /// <summary>
        /// Срок, по истечении которого, выполняется запрос обновления данных о пользователе<br/>
        /// <em>(если этот функционал включен в принципе)</em>
        /// </summary>
        private static readonly TimeSpan DATA_ACTUALITY_LIMIT = TimeSpan.FromDays(3);

        /// <summary>
        /// Длина секретного кода
        /// </summary>
        private const int INVITATION_CODE_LENGTH = 6;

        #endregion

        /// <summary>
        /// Получить строго типизированный идентификатор грейна
        /// </summary>
        private UserGuid GetUserId() => new(this.GetPrimaryKey());

        #region Активация

        public override async Task OnActivateAsync(CancellationToken cancellationToken)
        {
            await base.OnActivateAsync(cancellationToken);

            if (IS_NAME_AUTOUPDATE_ENABLED && grainState.RecordExists)
            {
                if ((grainState.State.UpdatedAt is null) || (DATA_ACTUALITY_LIMIT < DateTime.UtcNow - grainState.State.UpdatedAt.Value))
                {
                    await EnqueueUpdateAsync(cancellationToken);
                }
            }
        }

        #endregion

        #region Реализация публичных интерфейсов

        public Task<bool> ExistsAsync(CancellationToken cancellationToken = default) => Task.FromResult(grainState.RecordExists);

        public async Task CreateAsync(string fullName, AccountName username, TeacherKey? teacherKey, CancellationToken cancellationToken = default)
        {
            if (grainState.RecordExists)
            {
                throw new InvalidOperationException("Этот метод можно вызывать только у пользователей, еще ни разу не сохранявших свое состояние");
            }

            grainState.State.Account = username;
            grainState.State.FullName = NameNormalizer.Normalize(fullName);
            grainState.State.TeacherKey = teacherKey;

            await grainState.WriteStateAsync(cancellationToken);
        }

        public async Task CreateAsync(string fullName, EmailAddress? emailAddress, PhoneNumber? phoneNumber, bool isExternal, CancellationToken cancellationToken = default)
        {
            if (grainState.RecordExists)
            {
                throw new InvalidOperationException("Этот метод можно вызывать только у пользователей, еще ни разу не сохранявших свое состояние");
            }

            grainState.State.Account = new AccountName(GetUserId().ToString());
            grainState.State.FullName = NameNormalizer.Normalize(fullName);
            grainState.State.EmailAddress = emailAddress;
            grainState.State.PhoneNumber = phoneNumber;
            grainState.State.IsExternal = isExternal;

            await grainState.WriteStateAsync(cancellationToken);
        }

        public async Task<PersonDetails> GetDetailsAsync(CancellationToken cancellationToken = default)
        {
            var userId = GetUserId();

            if (grainState.RecordExists)
            {
                Uri? avatarUrl = null;

                if (!string.IsNullOrWhiteSpace(grainState.State.AvatarFileName))
                {
                    try
                    {
                        avatarUrl = await fileStorage.GetRelativeUrl(FileContext.Avatars, grainState.State.AvatarFileName, cancellationToken);
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, "Не удалось получить URL аватарки пользователя [{userId}]", userId);
                    }
                }

                var s = grainState.State;

                return new PersonDetails(s.Id, userId, s.Account, s.FullName, avatarUrl, s.PhoneNumber, s.EmailAddress, s.ExternalEmailAddress, s.TeacherKey, s.GitLabId, s.Permissions, s.IsExternal);
            }

            throw new PersonDoesNotExistException(GetUserId());
        }

        public async Task UploadAvatarAsync(string name, byte[] content, CancellationToken cancellationToken = default)
        {
            if (!grainState.RecordExists)
            {
                throw new PersonDoesNotExistException(GetUserId());
            }

            var newFilename = await fileStorage.CreateWithRandomNameAsync(FileContext.Avatars, name, content, cancellationToken);

            string? oldFilename = grainState.State.AvatarFileName;

            grainState.State.AvatarFileName = newFilename;

            await grainState.WriteStateAsync(cancellationToken);

            var avatarUrl = await fileStorage.GetRelativeUrl(FileContext.Avatars, newFilename, cancellationToken);

            await eventBus.PublishAsync(new PersonAvatarChanged(new UserGuid(this.GetPrimaryKey()), avatarUrl.ToString()), cancellationToken);

            if (!string.IsNullOrWhiteSpace(oldFilename))
            {
                await fileStorage.DeleteAsync(FileContext.Avatars, oldFilename, cancellationToken);
            }
        }

        public async Task DeleteAvatarAsync(CancellationToken cancellationToken = default)
        {
            if (!grainState.RecordExists)
            {
                throw new PersonDoesNotExistException(GetUserId());
            }

            if (!string.IsNullOrWhiteSpace(grainState.State.AvatarFileName))
            {
                await fileStorage.DeleteAsync(FileContext.Avatars, grainState.State.AvatarFileName, cancellationToken);

                grainState.State.AvatarFileName = null;

                await grainState.WriteStateAsync(cancellationToken);

                await eventBus.PublishAsync(new PersonAvatarChanged(GetUserId(), null), cancellationToken);
            }
        }

        public async Task SetContactsAsync(EmailAddress? emailAddress, PhoneNumber? phoneNumber, CancellationToken cancellationToken = default)
        {
            if (!grainState.RecordExists)
            {
                throw new PersonDoesNotExistException(GetUserId());
            }

            grainState.State.EmailAddress = emailAddress;
            grainState.State.PhoneNumber = phoneNumber;

            await grainState.WriteStateAsync(cancellationToken);
        }

        public Task<string> GenerateInvitationCodeAsync(CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();

            //if (!userState.RecordExists)
            //{
            //    throw new UserDoesNotExistException(GetUserId());
            //}

            //string secret;
            //bool success;

            //var userId = GetUserId();

            //do
            //{
            //    secret = GenerateNewSecretCode(INVITATION_CODE_LENGTH);

            //    var invitation = GrainFactory
            //        .GetGrain<IUserInvitationGrain>(secret)
            //        .AsReference<IUserInvitationGrainInternal>();

            //    success = await invitation.TrySetUserId(userId);
            //}
            //while (!success);

            //return secret;
        }

        public async Task CloseBotModalAsync(CancellationToken cancellationToken = default)
        {
            if (grainState.RecordExists)
            {
                grainState.State.BotModalClosedAt = DateTime.UtcNow;

                await grainState.WriteStateAsync(cancellationToken);
            }
        }

        public async Task CloseAdvertAsync(CancellationToken cancellationToken = default)
        {
            if (grainState.RecordExists)
            {
                grainState.State.AdvertClosedAt = DateTime.UtcNow;

                await grainState.WriteStateAsync(cancellationToken);
            }
        }

        public async Task SetPermissionsAsync(UserPermissions permissions, CancellationToken cancellationToken = default)
        {
            if (grainState.RecordExists)
            {
                grainState.State.Permissions = permissions;

                await grainState.WriteStateAsync(cancellationToken);
            }
        }

        public async Task EnqueueUpdateAsync(CancellationToken cancellationToken = default)
        {
            if (grainState.RecordExists)
            {
                var worker = GrainFactory.GetGrain<IUserExternalSourceGrain>(Guid.Empty);

                await worker.EnqueueUserUpdateAsync(GetUserId(), cancellationToken);
            }
        }

        public async Task UpdateGitLabIdAsync(GitLabUserId gitLabUserId, CancellationToken cancellationToken = default)
        {
            if (grainState.RecordExists)
            {
                if (grainState.State.GitLabId != gitLabUserId)
                {
                    grainState.State.GitLabId = gitLabUserId;

                    await grainState.WriteStateAsync(cancellationToken);

                    logger.LogInformation("Пользователю [{fullName}] создан аккаунт #{gitLabUserId} в GitLab", grainState.State.FullName, gitLabUserId);
                }
            }
        }

        #region Обновление из внешних источников

        public async Task UpdateAsync(string fullName, EmailAddress? emailAddress, PhoneNumber? phoneNumber, CancellationToken cancellationToken = default)
        {
            var userId = GetUserId();

            if (!grainState.RecordExists)
            {
                throw new PersonDoesNotExistException(userId);
            }

            var oldName = grainState.State.FullName;
            var newName = fullName;

            grainState.State.FullName = fullName;
            grainState.State.EmailAddress = emailAddress;
            grainState.State.PhoneNumber = phoneNumber;
            grainState.State.UpdatedAt = DateTime.UtcNow;

            await grainState.WriteStateAsync(cancellationToken);

            if (oldName != fullName)
            {
                logger.LogInformation("ФИО пользователя [{UserId}] обновлены: {OldValue} => {NewValue}", userId, oldName, newName);

                await eventBus.PublishAsync(new PersonFullNameChanged(userId, newName), cancellationToken);
            }
        }

        public async Task UpdateAsync(string fullName, EmailAddress? emailAddress, bool isExternal, CancellationToken cancellationToken = default)
        {
            var userId = GetUserId();

            if (!grainState.RecordExists)
            {
                throw new PersonDoesNotExistException(userId);
            }

            var oldName = grainState.State.FullName;
            var newName = fullName;

            grainState.State.FullName = fullName;
            grainState.State.EmailAddress = emailAddress;
            grainState.State.IsExternal = isExternal;
            grainState.State.UpdatedAt = DateTime.UtcNow;

            await grainState.WriteStateAsync(cancellationToken);

            if (oldName != fullName)
            {
                logger.LogInformation("ФИО пользователя [{UserId}] обновлены: {OldValue} => {NewValue}", userId, oldName, newName);

                await eventBus.PublishAsync(new PersonFullNameChanged(userId, newName), cancellationToken);
            }
        }

        #endregion

        #endregion

        #region Обработка событий

        //public async Task OnSubscribed(IStreamSubscriptionHandleFactory handleFactory)
        //{
        //    var streamId = handleFactory.StreamId;
        //    var streamNamespace = streamId.GetNamespace();

        //    if (streamNamespace == nameof(PersonProfileFetched))
        //    {
        //        await handleFactory.Create<PersonProfileFetched>().ResumeAsync(this);
        //    }
        //    // 2. Если Orleans доставляет стрим для GitLab
        //    else if (streamNamespace == nameof(GitLabAccountCreated))
        //    {
        //        await handleFactory.Create<GitLabAccountCreated>().ResumeAsync(this);
        //    }
        //}

        //public async Task OnNextAsync(PersonProfileFetched item, StreamSequenceToken? token = null)
        //{
        //    var userId = GetUserId();

        //    var oldDisplayedname = userState.State.Fullname;
        //    var newDisplayedName = BuildFullName(item.LastName, item.FirstName, item.MiddleName);

        //    var isNameChanged = oldDisplayedname != newDisplayedName;

        //    userState.State.Fullname = newDisplayedName;
        //    userState.State.ExtEmail = item.EmailAddress?.ToString();
        //    userState.State.IsExternal = item.IsExternal;
        //    userState.State.NameUpdatedAt = DateTime.UtcNow;

        //    await userState.WriteStateAsync();

        //    if (isNameChanged)
        //    {
        //        logger.LogInformation("ФИО пользователя {AccountName} обновлены: {OldValue} => {NewValue}", userState.State.Account, oldDisplayedname, newDisplayedName);

        //        await streamProvider.PublishEventAsync(userId.Value, new UserFullNameChanged(userState.State.Fullname));
        //    }
        //    else
        //    {
        //        logger.LogInformation("ФИО пользователя {AccountName} не менялись", userState.State.Account);
        //    }
        //}

        //public async Task OnNextAsync(GitLabAccountCreated item, StreamSequenceToken? token = null)
        //{
        //    userState.State.GitLabId = item.GitLabUserId.Value;

        //    await userState.WriteStateAsync();

        //    logger.LogInformation("Для пользователя {AccountName} создан GitLab аккаунт: #{GitLabId}", userState.State.Account, item.GitLabUserId);
        //}

        //public Task OnErrorAsync(Exception ex) => Task.CompletedTask; // TODO: логировать?

        #endregion

        #region static helpers

        /// <summary>
        /// Склеить ФИО из фамилии, имени и отчества (с учетом возможного отсутствия некоторых частей)
        /// </summary>
        private static string BuildFullName(params string?[] nameParts)
        {
            return string.Join(' ', nameParts.Where(x => !string.IsNullOrWhiteSpace(x))).Trim();
        }

        /// <summary>
        /// Сгенерировать новый секретный код
        /// </summary>
        private static string GenerateNewSecretCode(int length)
        {
            const string availableChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

            var random = new Random();

            char[] randomChars = [.. Enumerable.Repeat(availableChars, length).Select(s => s[random.Next(s.Length)])];

            return new string(randomChars);
        }

        #endregion

        /// <summary>
        /// Исключение: пользователь не найден (т.е. отсутствует в БД)
        /// </summary>
        internal class PersonDoesNotExistException(UserGuid id) : InvalidOperationException($"Пользователь [{id}] не найден")
        {
        }
    }
}
