using NLog;
using TeamProject.App.BackgroundServices.DataMigration;
using TeamProject.App.Configuration.Maintenance;
using TeamProject.App.Configuration.ServiceCollectionExtensions;
using TeamProject.App.Configuration.WebApplicationBuilderExtensions;
using TeamProject.App.Implementation;
using TeamProject.App.Modules;
using TeamProject.App.Services.BackgroundServices;
using TeamProject.App.Services.EntityUtils;
using TeamProject.App.Services.Metrics;
using TeamProject.Catalog;
using TeamProject.Core.Domain.Services;
using TeamProject.Infrastructure.Auth;
using TeamProject.Infrastructure.Configuration;
using TeamProject.Infrastructure.EventBus;
using TeamProject.Infrastructure.FeatureFlags;
using TeamProject.Infrastructure.FileStorage;
using TeamProject.Integrations.ServiceBus;
using TeamProject.Modules.Companies;
using TeamProject.Modules.LowLevel;
using TeamProject.Modules.Periods.Storage;
using TeamProject.Modules.Protections.Storage;
using TeamProject.Modules.Teachers;
using TeamProject.Modules.Users;
using TeamProject.Presentation.Consumer;
using TeamProject.Presentation.Scheduler;
using TeamProject.Presentation.WebApi;
using TeamProject.Projects;
using TeamProject.Shared;
using TeamProject.Showcase;

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.LoadEnvironmentVariables(); // должно быть самым первым вызванным методом

    GlobalAppSettingsConfigurator.ConfigureAppSettings(builder.Services, builder.Configuration);

    var jwtIssuer = builder.Configuration["JWT_ISSUER"]; // TODO: переделать, брать настройки из синглтона IKeyCloakSettings, используя IConfigureNamedOptions<JwtBearerOptions>

    builder
        .ConfigureLogging()
        .ConfigureOrleans()
        .ConfigurePostgres();

    var otelCollectorUrl = builder.Configuration["OTEL_COLLECTOR_URL"];

    builder.Services
        .AddHttpClient()
        .AddMemoryCache()
        .AddHttpContextAccessor()
        .ConfigureAppAuth(jwtIssuer ?? string.Empty)
        .ConfigureAppWebApi()
        .AddSingleton<MaintenanceMode>()
        .ConfigureObservability(otelCollectorUrl)
        .AddHostedService<DataMigrationBackgroundService>()
        .AddScoped<IDomainEventDispatcher, DomainEventDispatcher>()
        .AddFilesystemFileStorage()
        .AddFeatureFlags()
        .AddScheduler()
        .AddEventBus()
        .AddServiceBusConsumer()
        .AddServiceBusPublisher()
        .AddCompaniesModule()
        .AddPeriodsModule()
        .AddProtectionsModule()
        .AddUsersModule()
        .AddTeachersModule(options =>
        {
            var baseUrl = builder.Configuration["RUNP_BASE_URL"] ?? throw new NullReferenceException("RUNP_BASE_URL is not set");
            var username = builder.Configuration["RUNP_USERNAME"] ?? throw new NullReferenceException("RUNP_USERNAME is not set");
            var password = builder.Configuration["RUNP_PASSWORD"] ?? throw new NullReferenceException("RUNP_PASSWORD is not set");

            options.SetBaseUrl(baseUrl);
            options.UseBasicAuth(username, password);
        })
        .AddSingleton<IUserDetailsAccessor, UserDetailsAccessor>()
        .RegisterIntegrationServices(builder.Configuration)
        .RegisterTeamProjectServices()
        .RegisterModule<AppModule>()
        .RegisterModule<LowLevelModule>()
        .RegisterModule<ProjectsModule>()
        .RegisterModule<ShowcaseModule>()
        .RegisterModule<CatalogModuleRegistration>()
        .RegisterModule<WebApiModule>()
        ;

    // Регистрация миграций данных (будут выполнены после полной готовности приложения, включая выполнение миграций схемы данных БД)
    //builder.Services
    //    .AddScoped<IDataMigration, CreateCompanyIndex>();

    // миграция логов действий пользователей в БД
    //builder.Services
    //    .AddHostedService<ImportUserActionLogBackgroundService>();

    // Запустить приложение
    if (builder.Configuration.GetValue<bool>("TASK_ASSIGNMENT_EMAIL_ENABLED")
        || builder.Configuration.GetValue<bool>("PROJECT_EMAIL_NOTIFICATIONS_ENABLED"))
    {
        if (!Uri.TryCreate(builder.Configuration["LK_NOTIFICATIONS_URL"], UriKind.Absolute, out var url)
            || url.Scheme != Uri.UriSchemeHttps
            || string.IsNullOrWhiteSpace(builder.Configuration["LK_NOTIFICATIONS_USERNAME"])
            || string.IsNullOrWhiteSpace(builder.Configuration["LK_NOTIFICATIONS_PASSWORD"])
            || !int.TryParse(builder.Configuration["LK_NOTIFICATIONS_SENDER_ID"], out _))
        {
            throw new InvalidOperationException("Task assignment email requires an HTTPS notification API and valid LK_NOTIFICATIONS_* settings.");
        }

        builder.Services.AddHostedService<TaskAssignmentEmailWorker>();
    }

    builder.RunTeamProjectApplication();
}
catch
{
    throw;
}
finally
{
    // Ensure to flush and stop internal timers/threads before application-exit (Avoid segmentation fault on Linux)
    LogManager.Shutdown();
}
