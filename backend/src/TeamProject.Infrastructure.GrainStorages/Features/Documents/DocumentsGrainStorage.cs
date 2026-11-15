using Orleans.Storage;

namespace TeamProject.Infrastructure.GrainStorages.Features.Documents
{
    internal class DocumentsGrainStorage : IGrainStorage
    {
        public Task ReadStateAsync<T>(string stateName, GrainId grainId, IGrainState<T> grainState)
        {
            if (grainState is IGrainState<Guid> state)
            {

            }
            return Task.CompletedTask;
        }

        public Task WriteStateAsync<T>(string stateName, GrainId grainId, IGrainState<T> grainState)
        {
            throw new NotImplementedException();
        }

        public Task ClearStateAsync<T>(string stateName, GrainId grainId, IGrainState<T> grainState)
        {
            throw new NotImplementedException();
        }
    }
}
