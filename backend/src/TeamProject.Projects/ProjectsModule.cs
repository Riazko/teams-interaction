using Microsoft.Extensions.DependencyInjection;
using TeamProject.Domain.Events;
using TeamProject.Domain.Shared.Modularity;
using TeamProject.Modules.Companies.Contract.Events;
using TeamProject.Projects.API;
using TeamProject.Projects.Consumers;
using TeamProject.Projects.Contract;
using TeamProject.Projects.Domain.Interfaces;
using TeamProject.Projects.Infrastructure.DB.DbContexts;
using TeamProject.Projects.Infrastructure.Provider;
using TeamProject.Projects.Services;
using TeamProject.Shared.EventBus;

namespace TeamProject.Projects
{
    public class ProjectsModule : IModule
    {
        public void Register(IServiceCollection services)
        {
            services.AddDbContext<ProjectsDbContext>();
            services.AddScoped<IProjectRepository, ProjectsDbContext>();
            services.AddScoped<IProjectProvider, ProjectProvider>();

            services.AddScoped<UpdateProjectService>();
            services.AddScoped<RemoveExpertService>();

            services.AddScoped<IProjectsModuleAPI, ProjectsModuleAPI>();

            services.RegisterEventHandler<ProjectTeamsStatusChanged, NotifyPartnerOnProjectTeamsStatusChanged>();
            services.RegisterEventHandler<CompanyTitleChanged, UpdateProjectsOnCompanyTitleChanged>();
        }
    }
}
