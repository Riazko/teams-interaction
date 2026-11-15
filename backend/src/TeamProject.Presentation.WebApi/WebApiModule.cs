using Microsoft.Extensions.DependencyInjection;
using TeamProject.Domain.Shared.Modularity;
using TeamProject.Module;
using TeamProject.Presentation.WebApi.Endpoints.Admin.FeatureFlags;
using TeamProject.Presentation.WebApi.Endpoints.Admin.Impersonation;
using TeamProject.Presentation.WebApi.Endpoints.Admin.Periods;
using TeamProject.Presentation.WebApi.Endpoints.Admin.Users;
using TeamProject.Presentation.WebApi.Endpoints.Companies;
using TeamProject.Presentation.WebApi.Endpoints.Example;
using TeamProject.Presentation.WebApi.Endpoints.Filters;
using TeamProject.Presentation.WebApi.Endpoints.Integrations;
using TeamProject.Presentation.WebApi.Endpoints.Iteration;
using TeamProject.Presentation.WebApi.Endpoints.Participant;
using TeamProject.Presentation.WebApi.Endpoints.Proxy;
using TeamProject.Presentation.WebApi.Endpoints.Showcase;
using TeamProject.Presentation.WebApi.Endpoints.Telegram;
using TeamProject.Presentation.WebApi.Endpoints.Testing;
using TeamProject.Presentation.WebApi.Endpoints.User;
using TeamProject.Presentation.WebApi.Endpoints.Workspace;
using TeamProject.Presentation.WebApi.Endpoints.Workspace.Actions;
using TeamProject.Presentation.WebApi.Endpoints.Workspace.Documents;
using TeamProject.Presentation.WebApi.Endpoints.Workspace.Iterations;
using TeamProject.Presentation.WebApi.Endpoints.Workspace.Site;

namespace TeamProject.Presentation.WebApi
{
    /// <summary>
    /// Модуль, реализующий REST API на Presentation Layer
    /// </summary>
    public class WebApiModule : IModule
    {
        public void Register(IServiceCollection services)
        {
            AddCurrentUserEndpoints(services);
            AddWorkspaceEndpoints(services);
            AddAdminEndpoints(services);
            AddShowcaseEndpoints(services);
            AddIntegrationEndpoints(services);

            // для телеграм-бота
            services.RegisterEndpoint<GetUserByInvitationCodeEndpoint>();

            // публичные без аутентификации
            services.RegisterEndpoint<GetPeriodFilterOptionsEndpoint>();

            // организации
            services.RegisterEndpoint<GetCompaniesEndpoint>();

            // прочее
            services.RegisterEndpoint<ExampleEndpoint>();
            services.RegisterEndpoint<GetTeacherEndpoint>();
        }

        /// <summary>
        /// Зарегистрировать эндпойнты для текущего аутентифицированного пользователя
        /// </summary>
        private static void AddCurrentUserEndpoints(IServiceCollection services)
        {
            services.RegisterEndpoint<GetIsAdminEndpoint>();
            services.RegisterEndpoint<GetUserProfileEndpoint>();
            services.RegisterEndpoint<ChangeUserProfileEndpoint>();
            services.RegisterEndpoint<GetTelegramBotSecretEndpoint>();
            services.RegisterEndpoint<CloseTelegramBotModalEndpoint>();
            services.RegisterEndpoint<CloseAdvertEndpoint>();
        }

        /// <summary>
        /// Зарегистрировать эндпойнты для интерфейса администратора
        /// </summary>
        private static void AddAdminEndpoints(IServiceCollection services)
        {
            // управление имперсонацией
            services.RegisterEndpoint<GetImpersonatedUsersEndpoint>();
            services.RegisterEndpoint<CreateUserImpersonationEndpoint>();
            services.RegisterEndpoint<DeleteUserImpersonationEndpoint>();

            // управление системными (интеграционными) пользователями
            services.RegisterEndpoint<CreateSystemUserEndpoint>();

            // управление пользователями
            services.RegisterEndpoint<GetUserPermissionsEndpoint>();
            services.RegisterEndpoint<SetUserPermissionsEndpoint>();
            services.RegisterEndpoint<UpdateUserInfoEndpoint>();

            // управление периодами
            services.RegisterEndpoint<GetEduPeriodsEndpoint>();
            services.RegisterEndpoint<CreateEduPeriodEndpoint>();
            services.RegisterEndpoint<SetCurrentEduPeriodEndpoint>();

            // фиче-флаги
            services.RegisterEndpoint<GetFeatureFlagsEndpoint>();
            services.RegisterEndpoint<ChangeFeatureFlagEndpoint>();
        }

        /// <summary>
        /// Зарегистрировать эндпойнты для заданного рабочего пространства команды экземпляра проекта
        /// </summary>
        private static void AddWorkspaceEndpoints(IServiceCollection services)
        {
            services.RegisterEndpoint<GetWorkspaceBriefInfoEndpoint>();
            services.RegisterEndpoint<GetProjectDetailsEndpoint>();

            // actions
            services.RegisterEndpoint<InviteExpertsEndpoint>();
            services.RegisterEndpoint<PublishProjectResultDocumentsEndpoint>();
            services.RegisterEndpoint<ReOpenGradingEndpoint>();
            services.RegisterEndpoint<CompleteProjectEndpoint>();
            services.RegisterEndpoint<UncompleteProjectEndpoint>();
            services.RegisterEndpoint<UnlockTeamEndpoint>();

            // documents
            services.RegisterEndpoint<DownloadProjectAttachmentEndpoint>();
            services.RegisterEndpoint<DownloadProtocolEndpoint>();
            services.RegisterEndpoint<CreateProjectReportEndpoint>();
            services.RegisterEndpoint<CreateProjectPresentationEndpoint>();

            services.RegisterEndpoint<CreateFolderInRootFolderEndpoint>();
            services.RegisterEndpoint<CreateLinkInRootFolderEndpoint>();
            services.RegisterEndpoint<CreateFileInRootFolderEndpoint>();

            // папки в результатах проекта теперь создавать запрещено
            // endpoints.Add<CreateFolderInProjectResultFolderEndpoint>();
            services.RegisterEndpoint<CreateLinkInProjectResultFolderEndpoint>();
            services.RegisterEndpoint<CreateFileInProjectResultFolderEndpoint>();

            services.RegisterEndpoint<CreateFolderInIterationResultFolderEndpoint>();
            services.RegisterEndpoint<CreateLinkInIterationResultFolderEndpoint>();
            services.RegisterEndpoint<CreateFileInIterationResultFolderEndpoint>();

            services.RegisterEndpoint<CreateFolderInIterationAttachFolderEndpoint>();
            services.RegisterEndpoint<CreateLinkInIterationAttachFolderEndpoint>();
            services.RegisterEndpoint<CreateFileInIterationAttachFolderEndpoint>();

            services.RegisterEndpoint<CreateFolderInFolderEndpoint>();
            services.RegisterEndpoint<CreateLinkInFolderEndpoint>();
            services.RegisterEndpoint<CreateFileInFolderEndpoint>();

            services.RegisterEndpoint<DeleteDocumentEndpoint>();
            services.RegisterEndpoint<DownloadFileEndpoint>();

            // iterations
            services.RegisterEndpoint<GetIterationsEndpoint>();
            services.RegisterEndpoint<CreateIterationEndpoint>();

            // concrete iteration
            services.RegisterEndpoint<ChangeIterationEndpoint>();
            services.RegisterEndpoint<PublishIterationDocumentsEndpoint>();
            services.RegisterEndpoint<UnPublishIterationDocumentsEndpoint>();

            // students
            services.RegisterEndpoint<GetStudentsEndpoint>();

            // concrete participant (student)
            services.RegisterEndpoint<SetParticipantRoleEndpoint>();
            services.RegisterEndpoint<SetParticipantCompetencyBasedRoleEndpoint>();

            // results
            services.RegisterEndpoint<ApproveProjectInstanceResultEndpoint>();

            // public site
            services.RegisterEndpoint<SaveSitePrimaryDataEndpoint>();
            services.RegisterEndpoint<UploadMainImageForSiteEndpoint>();
            services.RegisterEndpoint<DeleteMainImageForSiteEndpoint>();
            services.RegisterEndpoint<UploadAdditionalImageForSiteEndpoint>();
            services.RegisterEndpoint<DeleteAdditionalImageForSiteEndpoint>();
        }

        private static void AddShowcaseEndpoints(IServiceCollection services)
        {
            services.RegisterEndpoint<DownloadShowcaseFileEndpoint>();
        }

        /// <summary>
        /// Зарегистрировать эндпойнты для интеграций
        /// </summary>
        private static void AddIntegrationEndpoints(IServiceCollection services)
        {
            // outgoing (proxy to external services)
            services.RegisterEndpoint<GetLkpCompetencesEndpoint>();
            services.RegisterEndpoint<GetLkpExpertsEndpoint>();
            services.RegisterEndpoint<GetLkpProgramsEndpoint>();

            // incoming
            services.RegisterEndpoint<ExportFileEndpoint>();
        }
    }
}
