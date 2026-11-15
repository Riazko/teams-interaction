using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Subgroup;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.Integrations
{
    public class ExportProjectExpertScoresEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/integrations/projects/{projectId}/expert-scores", HandleAsync)
                .AllowAnonymous()
                .WithTags("integrations")
                .Produces(StatusCodes.Status200OK);
        }

        private class ExportProjectExpertScoresResponse(InstanceNumber instanceNumber, IEnumerable<SubgroupId> subgroupIds, short? score)
        {
            [JsonPropertyName("instance_number")]
            public InstanceNumber InstanceNumber { get; } = instanceNumber;

            [JsonPropertyName("items")]
            public IEnumerable<SubgroupId> SubgroupIds { get; } = subgroupIds;

            [JsonPropertyName("experts_score_ext")]
            public short? Score { get; } = score;
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] ProjectId projectId,
            ICoreDbContext dbContext,
            CancellationToken cancellationToken)
        {
            var instances = await dbContext.GetProjectInstancesByProjectIdAsync(projectId, cancellationToken);

            var dto = new List<ExportProjectExpertScoresResponse>();

            foreach (var instance in instances.OrderBy(x => x.Number.Value))
            {
                var subgroupIds = instance.Subgroups
                    .Select(x => x.Id)
                    .OrderBy(x => x.Value);

                dto.Add(new ExportProjectExpertScoresResponse(instance.Number, subgroupIds, instance.ExpertsScore));
            }

            return Results.Ok(dto.AsEnumerable());
        }
    }
}
