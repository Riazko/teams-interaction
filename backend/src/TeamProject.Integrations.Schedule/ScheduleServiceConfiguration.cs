namespace TeamProject.Integrations.Schedule
{
    public class ScheduleServiceConfiguration
    {
        public ScheduleServiceConfiguration()
        {

        }

        private string? teacherScheduleBaseUrl;
        //private bool teacherScheduleUseBasicAuth = false;
        //private string? teacherScheduleUsername;
        //private string? teacherSchedulePassword;

        internal string GetTeacherScheduleBaseUrl() => teacherScheduleBaseUrl ?? throw new ScheduleServiceException("Teacher schedule baseUrl is not set");

        /// <summary>
        /// Задать адрес сервиса расписания занятий преподавателей
        /// </summary>
        public void SetBaseUrlForTeacherSchedule(string baseUrl)
        {
            teacherScheduleBaseUrl = baseUrl;
        }

        ///// <summary>
        ///// Использовать basic-аутентификацию при обращении к сервису расписания занятий преподавателей
        ///// </summary>
        //public void UseBasicAuthForTeacherSchedule(string username, string password)
        //{
        //    teacherScheduleUsername = username;
        //    teacherSchedulePassword = password;
        //    teacherScheduleUseBasicAuth = true;
        //}

        private string? studentScheduleBaseUrl;
        private bool studentScheduleUseBasicAuth = false;
        private string? studentScheduleUsername;
        private string? studentSchedulePassword;

        internal string GetStudentScheduleBaseUrl() => studentScheduleBaseUrl ?? throw new ScheduleServiceException("Student schedule baseUrl is not set");
        internal bool DoesStudentScheduleUseBasicAuth() => studentScheduleUseBasicAuth;
        internal string GetStudentScheduleUsername() => studentScheduleUsername ?? throw new ScheduleServiceException("Student schedule username is not set");
        internal string GetStudentSchedulePassword() => studentSchedulePassword ?? throw new ScheduleServiceException("Student schedule password is not set");

        /// <summary>
        /// Задать адрес сервиса расписания занятий преподавателей
        /// </summary>
        public void SetBaseUrlForStudentSchedule(string baseUrl)
        {
            studentScheduleBaseUrl = baseUrl;
        }

        /// <summary>
        /// Использовать basic-аутентификацию при обращении к сервису расписания занятий преподавателей
        /// </summary>
        public void UseBasicAuthForStudentSchedule(string username, string password)
        {
            studentScheduleUsername = username;
            studentSchedulePassword = password;
            studentScheduleUseBasicAuth = true;
        }

        private string? scheduleRabbitmqHost;
        private int? scheduleRabbitmqPort;
        private string? scheduleRabbitmqUsername;
        private string? scheduleRabbitmqPassword;
        private string? scheduleRabbitmqVirtualHost;
        private string? scheduleRabbitmqExchangeName;
        private string? scheduleRabbitmqRoutingKey;

        internal string GetScheduleRabbitmqHost() => scheduleRabbitmqHost ?? throw new ScheduleServiceException("Schedule RabbitMQ host is not set");
        internal int GetScheduleRabbitmqPort() => scheduleRabbitmqPort ?? throw new ScheduleServiceException("Schedule RabbitMQ port is not set");
        internal string GetScheduleRabbitmqUsername() => scheduleRabbitmqUsername ?? throw new ScheduleServiceException("Schedule RabbitMQ username is not set");
        internal string GetScheduleRabbitmqPassword() => scheduleRabbitmqPassword ?? throw new ScheduleServiceException("Schedule RabbitMQ password is not set");
        internal string GetScheduleRabbitmqVirtualHost() => scheduleRabbitmqVirtualHost ?? throw new ScheduleServiceException("Schedule RabbitMQ virtual host is not set");
        internal string GetScheduleRabbitmqExchangeName() => scheduleRabbitmqExchangeName ?? throw new ScheduleServiceException("Schedule RabbitMQ exchange name is not set");
        internal string GetScheduleRabbitmqRoutingKey() => scheduleRabbitmqRoutingKey ?? throw new ScheduleServiceException("Schedule RabbitMQ routing key is not set");

        public void UseRabbitmqServer(string host, int port)
        {
            scheduleRabbitmqHost = host;
            scheduleRabbitmqPort = port;
        }

        public void UseRabbitmqAuth(string username, string password)
        {
            scheduleRabbitmqUsername = username;
            scheduleRabbitmqPassword = password;
        }

        public void UseRabbitmqVirtualHost(string vhost)
        {
            scheduleRabbitmqVirtualHost = vhost;
        }

        public void UseRabbitmqExchange(string exchangeName, string routingKey)
        {
            scheduleRabbitmqExchangeName = exchangeName;
            scheduleRabbitmqRoutingKey = routingKey;
        }
    }
}
