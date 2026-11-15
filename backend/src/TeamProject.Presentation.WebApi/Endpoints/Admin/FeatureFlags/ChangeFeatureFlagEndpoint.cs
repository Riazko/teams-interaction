using TeamProject.Platform.FeatureFlags;
using TeamProject.Shared;

namespace TeamProject.Presentation.WebApi.Endpoints.Admin.FeatureFlags
{
    internal class ChangeFeatureFlagEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPatch("/api/v2/admin/features/{featureName}", HandleAsync)
                .RequireAuthorization()
                .WithTags("admin");
        }

        private record ChangeFeatureFlagRequest(bool? Enabled);

        private static async Task<IResult> HandleAsync(
            [FromRoute] string featureName,
            [FromBody] ChangeFeatureFlagRequest requestDTO,
            [FromServices] IFeatureRegistry featureRegistry,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            if (!user.GetOriginalUser().IsAdmin)
            {
                return Results.Forbid();
            }

            if (requestDTO.Enabled.HasValue && requestDTO.Enabled.Value)
            {
                await featureRegistry.EnableAsync(featureName, cancellationToken);
            }
            else
            {
                await featureRegistry.DisableAsync(featureName, cancellationToken);
            }

            return Results.NoContent();
        }
    }
}
