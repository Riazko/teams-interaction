using Microsoft.Extensions.FileProviders;
using Orleans.Dashboard;
using TeamProject.App.Configuration.Maintenance;
using TeamProject.App.Configuration.Presets;
using TeamProject.App.Implementation;
using TeamProject.App.Infrastructure;
using TeamProject.App.Services.Metrics;
using TeamProject.Infrastructure.EventBus;
using TeamProject.Platform.Settings;

namespace TeamProject.App.Configuration.WebApplicationBuilderExtensions
{
    internal static class AppRunner
    {
        public static void RunTeamProjectApplication(this WebApplicationBuilder builder)
        {
            var storagePath = builder.Configuration.GetValue<string>("STORAGE_PATH") ?? throw new Exception("STORAGE_PATH is null");

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                DbMigrator.Run(scope.ServiceProvider.GetRequiredService<IPostgresSettings>()); // Выполнить миграцию схемы БД
            }

            app.UseMiddleware<MaintenanceModeMiddleware>();

            //app.UseMiddleware<VogenExceptionMiddleware>();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
                app.UseCors(CorsPolicies.AllowAny.Name);

                app.UseStaticFiles(new StaticFileOptions
                {
                    FileProvider = new PhysicalFileProvider(storagePath),
                    RequestPath = "/media"
                });
            }

            app.UseAuthentication();
            app.UseAuthorization();
            //app.MapControllers();
            app.MapModuleEndpoints();
            app.MapOrleansDashboard(routePrefix: "/orleans").AllowAnonymous();

            app.MapGet("/metrics", (MetricsStore metricsStore) =>
            {
                return Results.Ok(metricsStore.GetHistory());
            });

            app.Lifetime.ApplicationStarted.Register(async () =>
            {
                await app.UseEventBusSubscriptions(app.Lifetime.ApplicationStopping);
            });
            //app.Lifetime.ApplicationStopping.Register(async () =>
            //{
            //    var eventBus = app.Services.GetRequiredService<IEventBus>();
            //    await eventBus.StopAsync();
            //});

            app.Run();
        }
    }
}
