using Npgsql;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.App.Infrastructure.DB.Interceptors;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Platform.Settings;

namespace TeamProject.App.Configuration.WebApplicationBuilderExtensions
{
    internal static class PostgresConfigurator
    {
        public static WebApplicationBuilder ConfigurePostgres(this WebApplicationBuilder builder)
        {
            builder.Services.AddSingleton<InjectServicesInterceptor>();

            builder.Services.AddDbContext<TeamProjectDbContext>();

            builder.Services.AddDbContext<ICoreDbContext, TeamProjectDbContext>();

            builder.Services.AddTransient(sp =>
            {
                //using var scope = sp.CreateScope();
                //var postgresSettings = scope.ServiceProvider.GetRequiredService<IPostgresSettings>();

                var postgresSettings = sp.GetRequiredService<IPostgresSettings>();

                return new NpgsqlConnection(postgresSettings.ConnectionString);
            });

            builder.Services.AddSingleton(sp =>
            {
                var postgresSettings = sp.GetRequiredService<IPostgresSettings>();

                return NpgsqlDataSource.Create(postgresSettings.ConnectionString);
            });

            return builder;
        }
    }
}
