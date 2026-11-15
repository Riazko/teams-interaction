using Microsoft.Extensions.DependencyInjection;
using TeamProject.Integrations.Users.Contract;

namespace TeamProject.Integrations.Users
{
    public static class UserServiceRegistration
    {
        public static IServiceCollection UseUserService(this IServiceCollection services, Action<UserServiceConfiguration> options)
        {
            services.AddHttpClient();
            services.Configure(options);
            services.AddSingleton<IUserService, UserService>();

            return services;
        }
    }
}
