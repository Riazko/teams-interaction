using TeamProject.App.Infrastructure.DB.Repositories;
using TeamProject.App.Modules;
using TeamProject.App.Repositories;
using TeamProject.App.Services;
using TeamProject.App.Services.BackgroundServices;
using TeamProject.App.Services.DocumentServices;
using TeamProject.App.Services.GradingServices;
using TeamProject.App.Services.InstanceServices;
using TeamProject.App.Services.NotifingServices;
using TeamProject.App.Services.ShowcaseServices;
using TeamProject.App.Services.TaskServices;
using TeamProject.App.Services.UpdateServices;
using TeamProject.Core.Domain.Services;
using TeamProject.Modules.Collaboration.Contract;
using TeamProject.Modules.Teams.Contract;
using TeamProject.Presentation.Scheduler.Services;

namespace TeamProject.App.Configuration.ServiceCollectionExtensions
{
    public static class ServicesRegistrar
    {
        /// <summary>
        /// Регистрация сервисов приложения
        /// </summary>
        public static IServiceCollection RegisterTeamProjectServices(this IServiceCollection services)
        {
            return services
                .AddHostedService<StartupService>()
                .AddScoped<IUserActionLog, UserActionLog>()
                // репозитории для доступа к данным
                .AddScoped<ITaskRepository, TaskRepository>()
                .AddScoped<ITaskAttachmentRepository, TaskAttachmentRepository>()
                .AddScoped<ITaskCommentRepository, TaskCommentRepository>()
                .AddScoped<ITaskStateChangeRepository, TaskStateChangeRepository>()
                .AddScoped<IEventRepository, EventRepository>()
                .AddScoped<IDiscussionMessageRepository, DiscussionMessageRepository>()
                .AddScoped<INotificationRepository, NotificationRepository>()
                .AddScoped<IGradeS2SRepository, GradeS2SRepository>()
                .AddScoped<IGradeS2CRepository, GradeS2CRepository>()
                .AddScoped<IGradeC2SRepository, GradeC2SRepository>()
                .AddScoped<IInstanceStudentResultRepository, InstanceStudentResultRepository>()
                // команды
                .AddScoped<MoveTaskService>()
                // сервисы слоя приложения
                .AddScoped<GetScheduleService>()
                .AddScoped<GetGradingDetailsService>()
                .AddScoped<GetIterationGradesService>()
                .AddScoped<GetResultGradesPageService>()
                .AddScoped<GetTeamPageService>()
                .AddScoped<GetTimelinePageService>()
                .AddScoped<GetProjectInstanceResultService>()
                .AddScoped<PublishMeetingService>()
                .AddScoped<GetDocumentsService>()
                .AddScoped<CalculateCuratorResultsService>()
                .AddScoped<CalculateProjectResultsService>()
                .AddScoped<ConvertScoresService>()
                .AddScoped<CreateGitLabWorkspaceService>()
                .AddScoped<NotifyAboutGradingPeriodBeganService>()
                .AddScoped<NotifyAboutGradingPeriodEndsService>()
                .AddScoped<NotifyAboutNewAssignedTaskService>()
                .AddScoped<NotifyAboutNewIterationService>()
                .AddScoped<NotifyAboutStudentBecameTeamLeaderService>()
                .AddScoped<NotifyAboutTaskDeadlineService>()
                .AddScoped<NotifyAboutTaskOnCheckingService>()
                .AddScoped<UpdateShowcaseService>()
                .AddScoped<SynchronizeExpertsService>()
                .AddScoped<UpdateCatalogueItemService>()
                .AddScoped<RabbitmqCleanerService>()
                // сервисы планировщика задач
                .AddScoped<IPartnerOutboxService, PartnerOutboxService>()
                .AddScoped<IUpdateCatalogService, UpdateCatalogService>()
                .AddScoped<IAutoApproveShowcaseService, AutoApproveShowcaseService>()
                .AddScoped<IUpdateProgramsService, UpdateProgramsService>()
                .AddScoped<INotifyProjectMembersService, NotifyProjectMembersService>()
                .AddScoped<INotifyAboutProjectProtectionService, NotifyAboutProjectProtectionService>()
                .AddScoped<INotifyProgramHeadsService, NotifyProgramHeadsService>()
                // костыли
                .AddScoped<ICollaborationModule, CollaborationModule>()
                .AddScoped<ITeamsModule, TeamsModule>()
                ;
        }
    }
}
