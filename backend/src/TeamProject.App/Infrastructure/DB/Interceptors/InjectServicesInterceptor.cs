using Microsoft.EntityFrameworkCore.Diagnostics;
using TeamProject.Core.Domain.Contracts;
using TeamProject.Core.Domain.Services;

namespace TeamProject.App.Infrastructure.DB.Interceptors
{
    public class InjectServicesInterceptor(
        IUserDetailsAccessor userDetailsAccessor,
        IGrainFactory grainFactory) : IMaterializationInterceptor
    {
        public object InitializedInstance(MaterializationInterceptionData materializationData, object instance)
        {
            if (instance is IHasUserDetails entityWithService)
            {
                entityWithService.InjectService(userDetailsAccessor);
            }

            if (instance is IEntityWithGrainFactory entityWithGrainFactory)
            {
                entityWithGrainFactory.InjectGrainFactory(grainFactory);
            }

            return instance;
        }
    }
}
