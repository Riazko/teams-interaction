using Microsoft.Extensions.DependencyInjection;
using TeamProject.Domain.Shared.Modularity;
using TeamProject.Module;
using TeamProject.Projects.Contract.Events;
using TeamProject.Shared.EventBus;
using TeamProject.Showcase.API;
using TeamProject.Showcase.Consumers;
using TeamProject.Showcase.Contract;
using TeamProject.Showcase.Contract.Events;
using TeamProject.Showcase.Data;
using TeamProject.Showcase.Endpoints;
using TeamProject.Showcase.Services;

namespace TeamProject.Showcase
{
    public class ShowcaseModule : IModule
    {
        public void Register(IServiceCollection services)
        {
            services.AddDbContext<ShowcaseDbContext>();

            services.AddScoped<IShowcaseModuleAPI, ShowcaseModuleAPI>();

            services.AddScoped<GetProgramsService>();
            services.AddScoped<GetExtraProgramsService>();
            services.AddScoped<GetAvailableEduPeriodsService>();
            services.AddScoped<GetShowcaseService>();

            services.RegisterEventHandler<ProjectCategoriesChanged, UpdateShowcaseOnProjectCategoriesChanged>();
            services.RegisterEventHandler<ProjectCustomerOrgChanged, UpdateShowcaseOnProjectCustomerChanged>();
            services.RegisterEventHandler<ProjectExtraProgramChanged, UpdateShowcaseOnProjectExtraProgramChanged>();
            services.RegisterEventHandler<ShowcaseSiteVisibilityChanged, PublishMessageOnSiteVisibilityChanged>();

            services.RegisterEndpoint<GetEduProgramsEndpoint>();
            services.RegisterEndpoint<GetExtraProgramsEndpoint>();
            services.RegisterEndpoint<GetPeriodsEndpoint>();
            services.RegisterEndpoint<GetShowcaseTypesEndpoint>();
            services.RegisterEndpoint<UpdateShowcaseEndpoint>();
            services.RegisterEndpoint<GetShowcaseExternalEndpoint>();
            services.RegisterEndpoint<GetShowcaseInternalEndpoint>();
        }
    }
}
