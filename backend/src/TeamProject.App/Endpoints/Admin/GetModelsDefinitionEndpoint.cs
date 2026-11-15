using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using System.Text.Json;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.Core.Domain.Auth;
using TeamProject.Shared;

namespace TeamProject.App.Endpoints.Admin
{
    internal class GetModelsDefinitionEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/admin/models", HandleAsync)
                .RequireAuthorization()
                .WithTags("admin");
        }

        private readonly static JsonSerializerOptions jsonSerializerOptions = new()
        {
            WriteIndented = true
        };

        private static Task<IResult> HandleAsync(
            TeamProjectDbContext dbContext,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            if (!user.GetOriginalUser().IsAdmin)
            {
                return Task.FromResult(Results.Forbid());
            }

            //var responseStr = dbContext.Model.ToDebugString(MetadataDebugStringOptions.LongDefault);
            //return Task.FromResult(Results.Content(responseStr, "text/plain", System.Text.Encoding.UTF8));

            var model = dbContext.Model;

            var modelDump = model.GetEntityTypes().Select(et => new
            {
                Entity = et.ClrType?.FullName ?? et.Name,
                Table = et.GetTableName(),
                Schema = et.GetSchema(),
                Properties = et.GetProperties().Select(p => new
                {
                    p.Name,
                    Column = p.GetColumnName(StoreObjectIdentifier.Table(et.GetTableName() ?? string.Empty, et.GetSchema())),
                    Type = p.ClrType?.Name,
                    p.IsNullable,
                    IsShadowProperty = p.IsShadowProperty(),
                    IsPrimaryKey = p.IsPrimaryKey(),
                    IsForeignKey = p.IsForeignKey(),
                    MaxLength = p.GetMaxLength(),
                    DefaultValue = p.GetDefaultValue(),
                    DefaultSql = p.GetDefaultValueSql(),
                    ComputedSql = p.GetComputedColumnSql()
                }),
                Navigations = et.GetNavigations().Select(n => new
                {
                    n.Name,
                    Target = n.TargetEntityType.ClrType?.Name ?? n.TargetEntityType.Name,
                    n.IsCollection,
                    ForeignKey = n.ForeignKey?.Properties.Select(p => p.Name)
                }),
                PrimaryKey = et.FindPrimaryKey()?.Properties.Select(p => p.Name),
                ForeignKeys = et.GetForeignKeys().Select(fk => new
                {
                    DependentProperties = fk.Properties.Select(p => p.Name),
                    PrincipalEntity = fk.PrincipalEntityType.ClrType?.Name ?? fk.PrincipalEntityType.Name,
                    PrincipalKey = fk.PrincipalKey.Properties.Select(p => p.Name),
                    fk.DeleteBehavior
                }),
                Indexes = et.GetIndexes().Select(i => new
                {
                    Properties = i.Properties.Select(p => p.Name),
                    i.IsUnique,
                    i.Name
                }),
            });

            var json = JsonSerializer.Serialize(modelDump, jsonSerializerOptions);

            return Task.FromResult(Results.Content(json, "text/json", System.Text.Encoding.UTF8));
        }
    }
}
