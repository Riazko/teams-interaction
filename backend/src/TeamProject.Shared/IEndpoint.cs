using Microsoft.AspNetCore.Routing;

namespace TeamProject.Shared
{
    public interface IEndpoint
    {
        void Register(IEndpointRouteBuilder builder);
    }
}
