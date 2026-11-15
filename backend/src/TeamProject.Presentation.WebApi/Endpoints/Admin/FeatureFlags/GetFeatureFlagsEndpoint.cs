using TeamProject.Platform.FeatureFlags;
using TeamProject.Shared;

namespace TeamProject.Presentation.WebApi.Endpoints.Admin.FeatureFlags
{
    internal class GetFeatureFlagsEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/admin/features", HandleAsync)
                .RequireAuthorization()
                .WithTags("admin");
        }

        private record GetFeatureFlagsResponse(string Name, string? Description, bool Enabled);

        private static async Task<IResult> HandleAsync(
            IAuthenticatedUser user,
            IFeatureRegistry featureRegistry,
            CancellationToken cancellationToken)
        {
            if (!user.GetOriginalUser().IsAdmin)
            {
                return Results.Forbid();
            }

            var features = await featureRegistry.GetFeaturesAsync(cancellationToken);

            return Results.Ok(features.Select(x => new GetFeatureFlagsResponse(x.Id, x.Description, x.IsEnabled)));
        }
    }
}
