using Microsoft.Extensions.DependencyInjection;
using TeamProject.Integrations.GitLab.Contract;

namespace TeamProject.Integrations.GitLab
{
    public static class GitLabServiceRegistration
    {
        public static IServiceCollection UseGitLabService(this IServiceCollection services, Action<GitLabServiceConfiguration> options)
        {
            services.AddHttpClient();
            services.Configure(options);
            services.AddSingleton<IGitLabService, GitLabService>();

            return services;
        }
    }
}
