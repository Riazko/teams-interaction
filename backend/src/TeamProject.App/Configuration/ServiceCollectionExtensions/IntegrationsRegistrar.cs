using TeamProject.Integrations.EduPrograms;
using TeamProject.Integrations.GitLab;
using TeamProject.Integrations.LKP;
using TeamProject.Integrations.Notifications;
using TeamProject.Integrations.Schedule;
using TeamProject.Integrations.Users;

namespace TeamProject.App.Configuration.ServiceCollectionExtensions
{
    public static class IntegrationsRegistrar
    {
        public static IServiceCollection RegisterIntegrationServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.UseNotificationService(options =>
            {
                var baseUrl = configuration["LK_NOTIFICATIONS_URL"] ?? throw new NullReferenceException("LK_NOTIFICATIONS_URL is not set");
                var username = configuration["LK_NOTIFICATIONS_USERNAME"] ?? throw new NullReferenceException("LK_NOTIFICATIONS_USERNAME is not set");
                var password = configuration["LK_NOTIFICATIONS_PASSWORD"] ?? throw new NullReferenceException("LK_NOTIFICATIONS_PASSWORD is not set");
                var senderId = int.Parse(configuration["LK_NOTIFICATIONS_SENDER_ID"] ?? throw new NullReferenceException("LK_NOTIFICATIONS_SENDER_ID is not set"));

                options.SetBaseUrl(baseUrl);
                options.UseBasicAuth(username, password);
                options.SetSenderId(senderId);
            });

            services.UseScheduleService(options =>
            {
                options.SetBaseUrlForTeacherSchedule("https://public-schedule-api.my1.urfu.ru"); // TODO: вынести в переменные окружения

                var studentScheduleBaseUrl = configuration["STUDENT_SCHEDULE_HOST"] ?? throw new NullReferenceException("STUDENT_SCHEDULE_HOST is not set");
                var studentScheduleUsername = configuration["STUDENT_SCHEDULE_USERNAME"] ?? throw new NullReferenceException("STUDENT_SCHEDULE_USERNAME is not set");
                var studentSchedulePassword = configuration["STUDENT_SCHEDULE_PASSWORD"] ?? throw new NullReferenceException("STUDENT_SCHEDULE_PASSWORD is not set");

                options.SetBaseUrlForStudentSchedule(studentScheduleBaseUrl);
                options.UseBasicAuthForStudentSchedule(studentScheduleUsername, studentSchedulePassword);

                var rabbitmqHost = configuration["SCHEDULE_RMQ_HOST"] ?? throw new NullReferenceException("SCHEDULE_RMQ_HOST is not set");
                var rabbitmqPort = int.Parse(configuration["SCHEDULE_RMQ_PORT"] ?? throw new NullReferenceException("SCHEDULE_RMQ_PORT is not set"));
                var rabbitmqVhost = configuration["SCHEDULE_RMQ_VHOST"] ?? throw new NullReferenceException("SCHEDULE_RMQ_VHOST is not set");
                var rabbitmqUsername = configuration["SCHEDULE_RMQ_USERNAME"] ?? throw new NullReferenceException("SCHEDULE_RMQ_USERNAME is not set");
                var rabbitmqPassword = configuration["SCHEDULE_RMQ_PASSWORD"] ?? throw new NullReferenceException("SCHEDULE_RMQ_PASSWORD is not set");
                var rabbitmqExchangeName = configuration["SCHEDULE_RMQ_EXCHANGE_NAME"] ?? throw new NullReferenceException("SCHEDULE_RMQ_EXCHANGE_NAME is not set");
                var rabbitmqRoutingKey = configuration["SCHEDULE_RMQ_ROUTING_KEY"] ?? throw new NullReferenceException("SCHEDULE_RMQ_ROUTING_KEY is not set");

                options.UseRabbitmqServer(rabbitmqHost, rabbitmqPort);
                options.UseRabbitmqVirtualHost(rabbitmqVhost);
                options.UseRabbitmqAuth(rabbitmqUsername, rabbitmqPassword);
                options.UseRabbitmqExchange(rabbitmqExchangeName, rabbitmqRoutingKey);
            });

            services.UseEduProgramService(options =>
            {
                var baseUrl = configuration["UPOP_HOST"] ?? throw new NullReferenceException("UPOP_HOST is not set");

                options.SetBaseUrl(baseUrl);
            });

            services.UsePartnerService(options =>
            {
                var baseUrl = configuration["LKP_HOST"] ?? throw new NullReferenceException("LKP_HOST is not set");
                var username = configuration["LKP_USERNAME"] ?? throw new NullReferenceException("LKP_USERNAME is not set");
                var password = configuration["LKP_PASSWORD"] ?? throw new NullReferenceException("LKP_PASSWORD is not set");

                options.SetBaseUrl(baseUrl);
                options.UseBasicAuth(username, password);
            });

            services.UseGitLabService(options =>
            {
                var baseUrl = configuration["GITLAB_URL"] ?? throw new NullReferenceException("GITLAB_URL is not set");
                var authToken = configuration["GITLAB_TOKEN"] ?? throw new NullReferenceException("GITLAB_TOKEN is not set");

                options.SetBaseUrl(baseUrl);
                options.SetAuthToken(authToken);
            });

            services.UseUserService(options =>
            {
                var baseUrl = configuration["LK_USER_URL"] ?? throw new NullReferenceException("LK_USER_URL is not set");
                var username = configuration["LK_USER_USERNAME"] ?? throw new NullReferenceException("LK_USER_USERNAME is not set");
                var password = configuration["LK_USER_PASSWORD"] ?? throw new NullReferenceException("LK_USER_PASSWORD is not set");

                options.SetBaseUrl(baseUrl);
                options.UseBasicAuth(username, password);

                var teacherServiceBaseUrl = configuration["USERS_HOST"] ?? throw new NullReferenceException("USERS_HOST is not set");

                options.SetTeacherServiceBaseUrl(teacherServiceBaseUrl);
            });

            return services;
        }
    }
}
