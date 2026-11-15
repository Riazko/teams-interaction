using Microsoft.Extensions.DependencyInjection;
using Orleans.Storage;
using TeamProject.Infrastructure.Orleans.Storage;
using TeamProject.Modules.Users.Grains.Person;
using TeamProject.Modules.Users.Grains.SystemUser;
using TeamProject.Modules.Users.Grains.UserImpersonation;

namespace TeamProject.Modules.Users.Storage
{
    public class UsersGrainStorage(IServiceProvider serviceProvider) : IGrainStorage
    {
        public const string NAME = "users_grain_storage";

        public Task ReadStateAsync<T>(string stateName, GrainId grainId, IGrainState<T> grainState)
        {
            return grainState switch
            {
                IGrainState<PersonState> personState => serviceProvider.GetRequiredService<ITypedGrainStateStorage<PersonState>>().ReadStateAsync(grainId, personState),
                IGrainState<UserImpersonationState> userImpersonationState => serviceProvider.GetRequiredService<ITypedGrainStateStorage<UserImpersonationState>>().ReadStateAsync(grainId, userImpersonationState),
                IGrainState<SystemUserState> systemUserState => serviceProvider.GetRequiredService<ITypedGrainStateStorage<SystemUserState>>().ReadStateAsync(grainId, systemUserState),
                _ => throw new NotSupportedException($"Тип стейта {typeof(T).Name} не поддерживается этим провайдером")
            };
        }

        public Task WriteStateAsync<T>(string stateName, GrainId grainId, IGrainState<T> grainState)
        {
            return grainState switch
            {
                IGrainState<PersonState> personState => serviceProvider.GetRequiredService<ITypedGrainStateStorage<PersonState>>().WriteStateAsync(grainId, personState),
                IGrainState<UserImpersonationState> userImpersonationState => serviceProvider.GetRequiredService<ITypedGrainStateStorage<UserImpersonationState>>().WriteStateAsync(grainId, userImpersonationState),
                IGrainState<SystemUserState> systemUserState => serviceProvider.GetRequiredService<ITypedGrainStateStorage<SystemUserState>>().WriteStateAsync(grainId, systemUserState),
                _ => throw new NotSupportedException($"Тип стейта {typeof(T).Name} не поддерживается этим провайдером")
            };
        }

        public Task ClearStateAsync<T>(string stateName, GrainId grainId, IGrainState<T> grainState)
        {
            return grainState switch
            {
                IGrainState<PersonState> personState => serviceProvider.GetRequiredService<ITypedGrainStateStorage<PersonState>>().ClearStateAsync(grainId, personState),
                IGrainState<UserImpersonationState> userImpersonationState => serviceProvider.GetRequiredService<ITypedGrainStateStorage<UserImpersonationState>>().ClearStateAsync(grainId, userImpersonationState),
                IGrainState<SystemUserState> systemUserState => serviceProvider.GetRequiredService<ITypedGrainStateStorage<SystemUserState>>().ClearStateAsync(grainId, systemUserState),
                _ => throw new NotSupportedException($"Тип стейта {typeof(T).Name} не поддерживается этим провайдером")
            };
        }
    }
}
