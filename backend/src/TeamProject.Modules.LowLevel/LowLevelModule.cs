using Microsoft.Extensions.DependencyInjection;
using TeamProject.Domain.Shared.Modularity;
using TeamProject.Modules.LowLevel.Contract;
using TeamProject.Modules.LowLevel.Implementation;

namespace TeamProject.Modules.LowLevel
{
    public class LowLevelModule : IModule
    {
        public void Register(IServiceCollection services)
        {
            services.AddScoped<ILowLevelModuleAPI, LowLevelModuleAPI>();
        }
    }
}
