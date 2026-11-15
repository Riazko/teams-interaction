using Microsoft.Extensions.DependencyInjection;

namespace TeamProject.Modules.Teachers
{
    public static class TeachersModuleRegistration
    {
        public static IServiceCollection AddTeachersModule(this IServiceCollection services, Action<TeacherServiceConnectionSettings> options)
        {
            var connectionsSettings = new TeacherServiceConnectionSettings();

            options.Invoke(connectionsSettings);

            services.AddSingleton(_ => connectionsSettings);

            return services;
        }
    }
}
