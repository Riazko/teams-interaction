using System.Collections.Immutable;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Users.Storage;

namespace TeamProject.Modules.Users.Grains.UserImpersonation
{
    internal class UserImpersonationGrain(
        [PersistentState(nameof(UserImpersonationState), UsersGrainStorage.NAME)] IPersistentState<UserImpersonationState> grainState) : Grain, IUserImpersonationGrain
    {
        public override async Task OnActivateAsync(CancellationToken cancellationToken)
        {
            await base.OnActivateAsync(cancellationToken);

            if (!grainState.RecordExists)
            {
                grainState.State.Impersonations = [];

                await grainState.WriteStateAsync(cancellationToken);
            }
        }

        public Task<bool> HasImpersonationAsync(UserGuid userGuid, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(grainState.State.Impersonations.ContainsKey(userGuid.Value));
        }

        public Task<UserGuid> GetImpersonatedUserIdAsync(UserGuid userGuid, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(new UserGuid(grainState.State.Impersonations[userGuid.Value]));
        }

        public Task<ImmutableDictionary<Guid, Guid>> GetImpersonationsAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult(grainState.State.Impersonations.ToImmutableDictionary());
        }

        public async Task EnableImpersonationAsync(UserGuid userGuid, UserGuid impersonationGuid, CancellationToken cancellationToken = default)
        {
            grainState.State.Impersonations[userGuid.Value] = impersonationGuid.Value;

            await grainState.WriteStateAsync(cancellationToken);
        }

        public async Task DisableImpersonationAsync(UserGuid userGuid, CancellationToken cancellationToken = default)
        {
            grainState.State.Impersonations.Remove(userGuid.Value);

            await grainState.WriteStateAsync(cancellationToken);
        }
    }
}
