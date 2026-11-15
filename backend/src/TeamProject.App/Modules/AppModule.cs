using TeamProject.App.Consumers.OnDailyTimerTriggered;
using TeamProject.App.Consumers.OnExpertInvited;
using TeamProject.App.Consumers.OnIterationCreated;
using TeamProject.App.Consumers.OnIterationDeleted;
using TeamProject.App.Consumers.OnMeetingChanged;
using TeamProject.App.Consumers.OnMeetingCreated;
using TeamProject.App.Consumers.OnMeetingDeleted;
using TeamProject.App.Consumers.OnProjectChanged;
using TeamProject.App.Consumers.OnProjectInstanceCreated;
using TeamProject.App.Consumers.OnProjectInstanceResultChanged;
using TeamProject.App.Consumers.OnProtectionChanged;
using TeamProject.App.Consumers.OnProtectionCreated;
using TeamProject.App.Consumers.OnShowcaseSiteUpdateRequested;
using TeamProject.App.Consumers.OnSubgroupMessageReceived;
using TeamProject.App.Consumers.OnTaskAssignedToStudent;
using TeamProject.App.Consumers.OnWorkspaceIndexUpdateRequested;
using TeamProject.App.Consumers.ParticipantEvents;
using TeamProject.App.Consumers.ProjectInstanceEvents;
using TeamProject.App.Consumers.UsersModuleEvents;
using TeamProject.App.Endpoints.Admin;
using TeamProject.App.Endpoints.Bulk;
using TeamProject.App.Endpoints.Discussions;
using TeamProject.App.Endpoints.Documents;
using TeamProject.App.Endpoints.Feedbacks;
using TeamProject.App.Endpoints.Global;
using TeamProject.App.Endpoints.Grading;
using TeamProject.App.Endpoints.Integrations;
using TeamProject.App.Endpoints.Integrations.ExportProjectInstances;
using TeamProject.App.Endpoints.Iterations;
using TeamProject.App.Endpoints.Meetings;
using TeamProject.App.Endpoints.Participants;
using TeamProject.App.Endpoints.Protection;
using TeamProject.App.Endpoints.RawSQL;
using TeamProject.App.Endpoints.Scores;
using TeamProject.App.Endpoints.Showcase;
using TeamProject.App.Endpoints.Site.IndustryExperts;
using TeamProject.App.Endpoints.Tasks;
using TeamProject.App.Endpoints.Telegram;
using TeamProject.App.Endpoints.Workspaces;
using TeamProject.App.Endpoints.Workspaces.Pages;
using TeamProject.App.Endpoints.Workspaces.Widgets;
using TeamProject.App.Services.InstanceServices;
using TeamProject.Domain.Events;
using TeamProject.Domain.Shared.Modularity;
using TeamProject.Module;
using TeamProject.Modules.Users.Contract.Events;
using TeamProject.Projects.Contract.Events;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Modules
{
    public class AppModule : IModule
    {
        public void Register(IServiceCollection services)
        {
            services.AddScoped<GetAverageExternalScoreService>();

            // on new date
            services.RegisterEventHandler<DailyTimerTriggeredEvent, DeleteOldNotifications>();
            services.RegisterEventHandler<DailyTimerTriggeredEvent, NotifyAboutTaskDeadline>();
            services.RegisterEventHandler<DailyTimerTriggeredEvent, NotifyAboutTaskOnChecking>();

            // on iteration created
            services.RegisterEventHandler<IterationCreated, UpdateIndexOnIterationCreated>();
            services.RegisterEventHandler<IterationCreated, NotifyStudentsOnIterationCreated>();

            // on iteration deleted
            services.RegisterEventHandler<IterationDeleted, UpdateIndexOnIterationDeleted>();

            // on task assigned to participant
            services.RegisterEventHandler<TaskAssignedToStudentEvent, NotifyOnTaskAssignedToStudent>();

            // on meeting created
            services.RegisterEventHandler<MeetingCreated, UpdateScheduleOnMeetingCreated>();

            // on meeting changed
            services.RegisterEventHandler<MeetingChanged, UpdateScheduleOnMeetingChanged>();

            // on meeting deleted
            services.RegisterEventHandler<MeetingDeleted, UpdateScheduleOnMeetingDeleted>();

            // on project instance result changed
            services.RegisterEventHandler<ProjectInstanceResultChanged, UpdateShowcaseOnResultChanged>();

            // ProjectInstanceCompleted
            services.RegisterEventHandler<ProjectInstanceCompleted, SaveScoresOnProjectInstanceCompleted>();
            services.RegisterEventHandler<ProjectInstanceCompleted, UpdateCatalogOnProjectInstanceCompleted>();
            services.RegisterEventHandler<ProjectInstanceCompleted, UpdateShowcaseOnProjectInstanceCompleted>();

            // ProjectInstanceUncompleted
            services.RegisterEventHandler<ProjectInstanceUncompleted, UpdateCatalogOnProjectInstanceUncompleted>();

            // ProjectInstanceCreated
            services.RegisterEventHandler<ProjectInstanceCreated, UpdateCatalogOnProjectInstanceCreated>();
            services.RegisterEventHandler<ProjectInstanceCreated, SynchronizeExpertsOnProjectInstanceCreated>();

            // project instance events
            services.RegisterEventHandler<ProjectInstanceExpertsChanged, UpdateShowcaseOnProjectInstanceExpertsChanged>();

            // project events
            services.RegisterEventHandler<ProjectExpertCreated, SynchronizeExpertsOnProjectExpertCreated>();
            services.RegisterEventHandler<ProjectExpertChanged, SynchronizeExpertsOnProjectExpertChanged>();
            services.RegisterEventHandler<ProjectExpertDeleted, SynchronizeExpertsOnProjectExpertDeleted>();
            services.RegisterEventHandler<ProjectEduPeriodChanged, UpdateProjectInstanceOnProjectEduPeriodChanged>();
            services.RegisterEventHandler<ProjectKindChanged, UpdateProjectInstanceOnProjectKindChanged>();
            services.RegisterEventHandler<ProjectTitleChanged, UpdateCatalogOnProjectTitleChanged>();
            services.RegisterEventHandler<ProjectPassportNumberChanged, UpdateCatalogOnProjectPassportNumberChanged>();
            services.RegisterEventHandler<ProjectCustomerOrgChanged, UpdateCatalogOnProjectCustomerOrgChanged>();
            services.RegisterEventHandler<ProjectThematicGroupCreated, UpdateProjectInstanceOnThematicGroupCreated>();
            services.RegisterEventHandler<ProjectThematicGroupDeleted, UpdateProjectInstanceOnThematicGroupDeleted>();

            // subgroup update
            services.RegisterEventHandler<SubgroupUpdateReceived, SaveOnSubgroupUpdateReceived>();
            services.RegisterEventHandler<SubgroupDeleteReceived, SaveOnSubgroupDeleteReceived>();

            // showcase
            services.RegisterEventHandler<ShowcaseSiteUpdateRequested, UpdateSiteOnShowcaseSiteUpdateRequested>();

            // participant
            services.RegisterEventHandler<ParticipantRoleChanged, UpdateCatalogOnParticipantRoleChanged>();
            services.RegisterEventHandler<ParticipantBecameTeamLeader, NotifyOnParticipantBecameTeamLeader>();
            services.RegisterEventHandler<CompetencyBasedRoleCreated, SentToServiceBusOnCompetencyBasedRoleCreated>();

            // user
            services.RegisterEventHandler<PersonFullNameChanged, UpdateCatalogOnPersonFullNameChanged>();
            services.RegisterEventHandler<PersonAvatarChanged, UpdateCatalogOnPersonAvatarChanged>();

            // on workspace index update requested
            services.RegisterEventHandler<WorkspaceIndexUpdateRequested, UpdateWorkspaceIndex>();

            // on protection created
            services.RegisterEventHandler<ProtectionCreated, SendToServiceBusOnProtectionCreated>();

            // on protection changed
            services.RegisterEventHandler<ProtectionChanged, SendToServiceBusOnProtectionChanged>();

            // on expert invited
            services.RegisterEventHandler<ExpertInvited, SynchronizeExpertsOnExpertInvited>();


            services.RegisterEndpoint<GetModelsDefinitionEndpoint>();
            services.RegisterEndpoint<RabbitmqEndpoint>();
            services.RegisterEndpoint<GetInstanceAggregateEndpoint>();
            //services.RegisterEndpoint<ChangeUserIdEndpoint>();

            services.RegisterEndpoint<ForceRunDailyJobsEndpoint>();
            services.RegisterEndpoint<GetUsersEndpoint>();

            services.RegisterEndpoint<GetMyProgramsEndpoint>();
            services.RegisterEndpoint<GetCuratorShowcasesEndpoint>();
            services.RegisterEndpoint<GetStudentsNumberByProgramIdEndpoint>();
            services.RegisterEndpoint<GetTotalNumberOfStudentsEndpoint>();
            services.RegisterEndpoint<GetEduProgramsEndpoint>();
            services.RegisterEndpoint<GetCompletedProjectsForStudentEndpoint>();
            services.RegisterEndpoint<GetStudentResultsByEduProgramEndpoint>();
            services.RegisterEndpoint<CreateIterationCustomerCommentEndpoint>();

            services.RegisterEndpoint<ExportProjectInstancesEndpoint>();
            services.RegisterEndpoint<ExportProjectExpertScoresEndpoint>();
            services.RegisterEndpoint<ExportScoresEndpoint>();
            services.RegisterEndpoint<GetProjectInstanceIdEndpoint>();
            services.RegisterEndpoint<GetTeacherMeetingsEndpoint>();

            services.RegisterEndpoint<GetCalendarWidgetEndpoint>();
            services.RegisterEndpoint<GetDocumentsWidgetEndpoint>();
            services.RegisterEndpoint<GetProgressWidgetEndpoint>();
            services.RegisterEndpoint<GetTeamWidgetEndpoint>();
            services.RegisterEndpoint<SyncWithGitLabEndpoint>();
            services.RegisterEndpoint<ChangeParticipantGitLabRoleEndpoint>();
            services.RegisterEndpoint<CloseGradingEndpoint>();

            services.RegisterEndpoint<GetWorkspaceIdByMeetingIdEndpoint>();
            services.RegisterEndpoint<GetMeetingsPageEndpoint>();
            services.RegisterEndpoint<GetMeetingEndpoint>();
            services.RegisterEndpoint<GetScheduleEndpoint>();
            services.RegisterEndpoint<CreateMeetingPageEndpoint>();
            services.RegisterEndpoint<CreateMeetingEndpoint>();
            services.RegisterEndpoint<ChangeMeetingEndpoint>();
            services.RegisterEndpoint<DeleteMeetingEndpoint>();

            services.RegisterEndpoint<GetDiscussionEndpoint>();
            services.RegisterEndpoint<CreateDiscussionMessageEndpoint>();
            services.RegisterEndpoint<DeleteDiscussionMessageEndpoint>();

            services.RegisterEndpoint<GetTaskEndpoint>();
            services.RegisterEndpoint<ChangeTaskEndpoint>();
            services.RegisterEndpoint<DeleteTaskEndpoint>();
            services.RegisterEndpoint<MoveTaskEndpoint>();
            services.RegisterEndpoint<CreateTaskEndpoint>();
            services.RegisterEndpoint<CreateTaskCommentEndpoint>();
            services.RegisterEndpoint<CreateTaskAttachmentEndpoint>();
            services.RegisterEndpoint<DownloadTaskAttachmentEndpoint>();
            services.RegisterEndpoint<ExportTasksAsExcelFileEndpoint>();
            services.RegisterEndpoint<OverrideGradesEndpoint>();
            services.RegisterEndpoint<GradeCuratorEndpoint>();
            services.RegisterEndpoint<GradeStudentEndpoint>();

            services.RegisterEndpoint<GetStudentRetakedScoreEndpoint>();
            services.RegisterEndpoint<SetStudentRetakedScoreEndpoint>();

            services.RegisterEndpoint<CreateIndustryExpertEndpoint>();
            services.RegisterEndpoint<ChangeIndustryExpertEndpoint>();
            services.RegisterEndpoint<DeleteIndustryExpertEndpoint>();

            services.RegisterEndpoint<GetShowcaseSiteEndpoint>();

            services.RegisterEndpoint<AcceptProtectionInviteEndpoint>();
            services.RegisterEndpoint<GetFeedbackForStudentEndpoint>();
            services.RegisterEndpoint<GetProtectionEndpoint>();
            services.RegisterEndpoint<GetProtectionFeedbackEndpoint>();
            services.RegisterEndpoint<GetProtectionPageEndpoint>();
            services.RegisterEndpoint<SaveFeedbackForStudentEndpoint>();
            services.RegisterEndpoint<SaveProtectionEndpoint>();
            services.RegisterEndpoint<SaveProtectionFeedbackEndpoint>();

            services.RegisterEndpoint<GetFeedbacksEndpoint>();
            services.RegisterEndpoint<GetFeedbackEndpoint>();
            services.RegisterEndpoint<SaveFeedbackEndpoint>();
            services.RegisterEndpoint<GetFeedbacksForProjectEndpoint>();
            services.RegisterEndpoint<GetExternalScoresEndpoint>();

            services.RegisterEndpoint<GetProtectionsEndpoint>();
            services.RegisterEndpoint<GetNotificationsEndpoint>();
            services.RegisterEndpoint<GetProjectInstanceNotificationsEndpoint>();

            services.RegisterEndpoint<UpdateIndexEndpoint>();
            services.RegisterEndpoint<UnpublishProjectResultDocumentsEndpoint>();

            AddEndpointsForGetPages(services);
            AddEndpointsForIteration(services);
            AddEndpointsForDocument(services);

            AddEndpointsForDocuments(services);
            AddEndpointsForTelegramBot(services);
            AddEndpointsForBulkCreating(services);
        }

        /// <summary>
        /// Эндпойнты, возвращающие данные для страниц (содержат данные множества сущностей и их связи между собой)
        /// </summary>
        private static void AddEndpointsForGetPages(IServiceCollection services)
        {
            services.RegisterEndpoint<TeamPageEndpoint>();
            services.RegisterEndpoint<TimelinePageEndpoint>();
            services.RegisterEndpoint<GetIterationGradesPageEndpoint>();
            services.RegisterEndpoint<ResultGradesPageEndpoint>();
            services.RegisterEndpoint<ResultPageEndpoint>();
            services.RegisterEndpoint<GradingDetailsPageEndpoint>();
        }

        private static void AddEndpointsForIteration(IServiceCollection services)
        {
            services.RegisterEndpoint<GetIterationEndpoint>();
            services.RegisterEndpoint<GetIterationTasksEndpoint>();
            services.RegisterEndpoint<GetIterationTaskAttachmentsEndpoint>();
            services.RegisterEndpoint<GetIterationCustomerCommentsEndpoint>();
            services.RegisterEndpoint<DeleteIterationEndpoint>();
        }

        private static void AddEndpointsForDocument(IServiceCollection services)
        {
            services.RegisterEndpoint<ChangeDocumentEndpoint>();
        }

        private static void AddEndpointsForDocuments(IServiceCollection services)
        {
            services.RegisterEndpoint<GetRootFolderDocumentsEndpoint>();
            services.RegisterEndpoint<GetProjectResultDocumentsEndpoint>();
            services.RegisterEndpoint<GetIterationResultsDocumentsEndpoint>();
            services.RegisterEndpoint<GetIterationAttachmentDocumentsEndpoint>();
            services.RegisterEndpoint<GetFolderDocumentsEndpoint>();
        }

        private static void AddEndpointsForTelegramBot(IServiceCollection services)
        {
            services.RegisterEndpoint<GetProjectsForUserEndpoint>();
            services.RegisterEndpoint<GetProjectInfoEndpoint>();
            services.RegisterEndpoint<GetCuratorEndpoint>();
            services.RegisterEndpoint<GetProgramHeadEndpoint>();
            services.RegisterEndpoint<GetStudentsEndpoint>();
            services.RegisterEndpoint<GetNotificationsForAllEndpoint>();
            services.RegisterEndpoint<GetNotificationsForProjectEndpoint>();
            services.RegisterEndpoint<GetNotificationsForUserEndpoint>();
            services.RegisterEndpoint<GetNotificationEndpoint>();
            services.RegisterEndpoint<DeleteNotificationEndpoint>();
        }

        private static void AddEndpointsForBulkCreating(IServiceCollection services)
        {
            services.RegisterEndpoint<CreateIterationsEndpoint>();
            services.RegisterEndpoint<CreateProtectionsEndpoint>();
        }
    }
}
