using TeamProject.Infrastructure.Orleans.Storage;
using TeamProject.Modules.Users.Grains.UserInvitation;

namespace TeamProject.Modules.Users.Storage.StateStorages
{
    internal class UserInvitationStateStorage : ITypedGrainStateStorage<UserInvitationState>
    {
        public Task ClearStateAsync(GrainId grainId, IGrainState<UserInvitationState> grainState, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task ReadStateAsync(GrainId grainId, IGrainState<UserInvitationState> grainState, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task WriteStateAsync(GrainId grainId, IGrainState<UserInvitationState> grainState, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
